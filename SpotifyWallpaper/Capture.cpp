#include <windows.h>
#include <mmdeviceapi.h>
#include <audioclient.h>
#include <audioclientactivationparams.h>
#include <wrl.h>
#include <wrl/implements.h>
#include <tlhelp32.h>
#include <map>
#include <set>
#include <algorithm>

using namespace Microsoft::WRL;

struct Handle {
    HANDLE value;
    ~Handle() { if (value && value != INVALID_HANDLE_VALUE) CloseHandle(value); }
};

extern "C" __declspec(dllexport) DWORD SpotifyRoot() {
    Handle snapshot{CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0)};
    PROCESSENTRY32W entry{sizeof(entry)};
    if (!Process32FirstW(snapshot.value, &entry)) return 0;
    DWORD session;
    ProcessIdToSessionId(GetCurrentProcessId(), &session);
    std::map<DWORD, DWORD> parents;
    do {
        DWORD owner;
        if (!_wcsicmp(entry.szExeFile, L"Spotify.exe") &&
            ProcessIdToSessionId(entry.th32ProcessID, &owner) && owner == session)
            parents[entry.th32ProcessID] = entry.th32ParentProcessID;
    } while (Process32NextW(snapshot.value, &entry));
    // Prefer the root of the largest Spotify tree when helper roots coexist.
    std::map<DWORD, int> sizes;
    for (auto item : parents) {
        DWORD root = item.first;
        std::set<DWORD> seen;
        while (parents.count(parents[root]) && seen.insert(root).second) root = parents[root];
        ++sizes[root];
    }
    DWORD best = 0;
    int count = 0;
    for (auto item : sizes) if (item.second > count) { best = item.first; count = item.second; }
    return best;
}

class Completion final : public RuntimeClass<RuntimeClassFlags<ClassicCom>,
    IActivateAudioInterfaceCompletionHandler, FtmBase> {
public:
    Handle done{CreateEventW(nullptr, TRUE, FALSE, nullptr)};
    STDMETHODIMP ActivateCompleted(IActivateAudioInterfaceAsyncOperation*) override {
        SetEvent(done.value);
        return S_OK;
    }
};

using Samples = void (__stdcall *)(const short*, UINT32);
#define CHECK(call) do { HRESULT result = (call); if (FAILED(result)) return result; } while (0)

static HRESULT Stream(DWORD pid, HANDLE stop, Samples samples) {
    Handle process{OpenProcess(SYNCHRONIZE, FALSE, pid)};
    if (!process.value) return HRESULT_FROM_WIN32(GetLastError());
    AUDIOCLIENT_ACTIVATION_PARAMS params{};
    params.ActivationType = AUDIOCLIENT_ACTIVATION_TYPE_PROCESS_LOOPBACK;
    params.ProcessLoopbackParams = {pid, PROCESS_LOOPBACK_MODE_INCLUDE_TARGET_PROCESS_TREE};
    PROPVARIANT variant{};
    variant.vt = VT_BLOB;
    variant.blob = {sizeof(params), reinterpret_cast<BYTE*>(&params)};
    auto completion = Make<Completion>();
    if (!completion || !completion->done.value) return E_OUTOFMEMORY;
    ComPtr<IActivateAudioInterfaceAsyncOperation> operation;
    CHECK(ActivateAudioInterfaceAsync(VIRTUAL_AUDIO_DEVICE_PROCESS_LOOPBACK, __uuidof(IAudioClient),
        &variant, completion.Get(), &operation));
    HANDLE waits[]{stop, process.value, completion->done.value};
    DWORD status = WaitForMultipleObjects(3, waits, FALSE, 10000);
    if (status != WAIT_OBJECT_0 + 2) return status == WAIT_TIMEOUT ? HRESULT_FROM_WIN32(ERROR_TIMEOUT) : S_FALSE;
    ComPtr<IUnknown> unknown;
    HRESULT activated;
    CHECK(operation->GetActivateResult(&activated, &unknown));
    CHECK(activated);
    ComPtr<IAudioClient> client;
    CHECK(unknown.As(&client));
    WAVEFORMATEX format{WAVE_FORMAT_PCM, 2, 48000, 192000, 4, 16, 0};
    CHECK(client->Initialize(AUDCLNT_SHAREMODE_SHARED,
        AUDCLNT_STREAMFLAGS_LOOPBACK | AUDCLNT_STREAMFLAGS_EVENTCALLBACK |
        AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM | AUDCLNT_STREAMFLAGS_SRC_DEFAULT_QUALITY,
        0, 0, &format, nullptr));
    Handle ready{CreateEventW(nullptr, FALSE, FALSE, nullptr)};
    if (!ready.value) return HRESULT_FROM_WIN32(GetLastError());
    CHECK(client->SetEventHandle(ready.value));
    ComPtr<IAudioCaptureClient> capture;
    CHECK(client->GetService(IID_PPV_ARGS(&capture)));
    CHECK(client->Start());
    waits[2] = ready.value;
    while (true) {
        status = WaitForMultipleObjects(3, waits, FALSE, 1000);
        if (status == WAIT_TIMEOUT) continue;
        if (status != WAIT_OBJECT_0 + 2) break;
        UINT32 frames;
        CHECK(capture->GetNextPacketSize(&frames));
        while (frames) {
            BYTE* data;
            DWORD flags;
            CHECK(capture->GetBuffer(&data, &frames, &flags, nullptr, nullptr));
            samples(flags & AUDCLNT_BUFFERFLAGS_SILENT ? nullptr : reinterpret_cast<short*>(data), frames);
            CHECK(capture->ReleaseBuffer(frames));
            CHECK(capture->GetNextPacketSize(&frames));
        }
    }
    return client->Stop();
}

extern "C" __declspec(dllexport) HRESULT Capture(DWORD pid, HANDLE stop, Samples samples) {
    HRESULT init = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
    if (FAILED(init)) return init;
    HRESULT hr = Stream(pid, stop, samples);
    CoUninitialize();
    return hr;
}
