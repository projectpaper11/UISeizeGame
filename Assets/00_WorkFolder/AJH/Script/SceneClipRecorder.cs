#if UNITY_EDITOR
// 셀렉트 씬과 강탈 장면을 자동으로 녹화하는 에디터 전용 도구 (빌드에는 포함되지 않음)
// 프로젝트 Temp/ajh_rec2.txt 에 세 줄(출력 폴더, ffmpeg 경로, select 또는 seize)을 쓰면 해당 씬을 실행해 녹화한다.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;
using Cysharp.Threading.Tasks;
using _00_WorkFolder.PAP._02_Scripts.UI;
using _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect;
using _00.Scripts.Select;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using Debug = UnityEngine.Debug;
using GUnit = _00_WorkFolder.PAP._02_Scripts.Unit.Unit;

namespace _00_WorkFolder.AJH.Script
{
    [InitializeOnLoad]
    public static class SceneClipRecorderHook
    {
        private const string SelectScenePath = "Assets/00_WorkFolder/KJS/03.Scenes/SelectScene.unity";
        private const string BattleScenePath = "Assets/00_WorkFolder/PAP/01_Scenes/BattleScene.unity";
        private const string StateKey = "AJH_SceneClipRecorder";
        private static double _nextCheck;

        private static string TriggerPath => Path.Combine(Directory.GetCurrentDirectory(), "Temp", "ajh_rec2.txt");
        internal static string StatusPath => Path.Combine(Directory.GetCurrentDirectory(), "Temp", "ajh_rec2_status.txt");

        static SceneClipRecorderHook()
        {
            EditorApplication.update += Poll;
            EditorApplication.playModeStateChanged += OnPlayMode;
        }

        private static void Poll()
        {
            if (EditorApplication.timeSinceStartup < _nextCheck) return;
            _nextCheck = EditorApplication.timeSinceStartup + 1.0;
            if (!File.Exists(TriggerPath) || EditorApplication.isPlayingOrWillChangePlaymode) return;

            string[] lines = File.ReadAllLines(TriggerPath);
            File.Delete(TriggerPath);
            if (lines.Length < 3) return;
            string mode = lines[2].Trim().ToLowerInvariant();
            SessionState.SetString(StateKey, string.Join("\n", lines.Take(3).Select(l => l.Trim())));
            File.WriteAllText(StatusPath, $"open {mode}\n");
            if (mode == "seize") PrepareBattleData();
            EditorSceneManager.OpenScene(mode == "seize" ? BattleScenePath : SelectScenePath);
            EditorApplication.EnterPlaymode();
        }

        private static void OnPlayMode(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.EnteredPlayMode) return;
            string state = SessionState.GetString(StateKey, "");
            if (string.IsNullOrEmpty(state)) return;
            SessionState.EraseString(StateKey);
            string[] p = state.Split('\n');
            var go = new GameObject("AJH_SceneClipRecorder");
            go.AddComponent<SceneClipRecorder>().Begin(p[0], p[1], p[2]);
        }

        // 전투 씬을 바로 열 수 있도록 플레이어=시즈, 적=백설공주로 메모리상에서만 채운다 (에셋 파일은 저장하지 않음)
        private static void PrepareBattleData()
        {
            var units = AllUnits();
            var hero = units.FirstOrDefault(u => u.isMain && u.unitName == "시즈") ?? units.FirstOrDefault(u => u.isMain);
            var foe = units.FirstOrDefault(u => u.unitName == "백설공주") ?? units.First(u => !u.isMain);
            foreach (string g in AssetDatabase.FindAssets("t:CurrentGameDataSO"))
            {
                var data = AssetDatabase.LoadAssetAtPath<CurrentGameDataSO>(AssetDatabase.GUIDToAssetPath(g));
                if (data == null) continue;
                data.PlayerUnitList = new List<UnitDataSO> { hero };
                data.TargetUnitList = new List<UnitDataSO> { foe };
            }
        }

        internal static List<UnitDataSO> AllUnits() => AssetDatabase.FindAssets("t:UnitDataSO")
            .Select(g => AssetDatabase.LoadAssetAtPath<UnitDataSO>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(u => u != null).ToList();
    }

    public class SceneClipRecorder : MonoBehaviour
    {
        private const int Fps = 30;
        private const int OutW = 960;

        private string _outDir, _ffmpeg, _mode;
        private bool _capturing;
        private int _frame;
        private string _frameDir;
        private readonly List<string> _log = new();

        public void Begin(string outDir, string ffmpeg, string mode)
        {
            _outDir = outDir; _ffmpeg = ffmpeg; _mode = mode;
            DontDestroyOnLoad(gameObject);
            Time.captureFramerate = Fps;
            StartCoroutine(mode == "seize" ? RunSeize() : RunSelect());
        }

        private void Status(string s)
        {
            _log.Add(DateTime.Now.ToString("HH:mm:ss ") + s);
            File.WriteAllLines(SceneClipRecorderHook.StatusPath, _log);
            Debug.Log("[SceneClipRecorder] " + s);
        }

        // ───────── 셀렉트 씬 ─────────
        private IEnumerator RunSelect()
        {
            Directory.CreateDirectory(_outDir);
            Status("select start");
            // 1) 사슬 흘러내림 → 프레임 내려와 걸림
            StartCapture("SelectIntro");
            yield return null;
            if (FadeManager.Instance != null) FadeManager.Instance = null;   // 고른 뒤 전투 씬으로 넘어가지 않게 (녹화 중에만)
            var frames = FindObjectsByType<FrameSelection>(FindObjectsSortMode.None)
                .Where(f => f.gameObject.activeInHierarchy).OrderBy(f => f.transform.position.x).ToList();
            Status($"frames={frames.Count}");
            yield return Wait(4.5f);
            yield return StopCapture("SelectIntro");
            if (frames.Count == 0) { Finish(); yield break; }

            FrameSelection pick = frames[frames.Count / 2];
            // 2) 마우스를 올리면 사슬이 덜컹임
            StartCapture("SelectHover");
            yield return Wait(0.3f);
            Pointer(pick.gameObject, ExecuteEvents.pointerEnterHandler);
            yield return Wait(1.0f);
            Pointer(pick.gameObject, ExecuteEvents.pointerExitHandler);
            yield return Wait(0.6f);
            yield return StopCapture("SelectHover");

            // 3) 고르면 사슬이 박히고, 끊어지고, 나머지 프레임이 떨어짐
            StartCapture("SelectPick");
            yield return Wait(0.3f);
            Pointer(pick.gameObject, ExecuteEvents.pointerEnterHandler);
            yield return Wait(0.3f);
            Pointer(pick.gameObject, ExecuteEvents.pointerClickHandler);
            yield return Wait(3.5f);
            yield return StopCapture("SelectPick");
            Status("done");
            Finish();
        }

        private static void Pointer<T>(GameObject go, ExecuteEvents.EventFunction<T> fn) where T : IEventSystemHandler
        {
            ExecuteEvents.Execute(go, new PointerEventData(EventSystem.current), fn);
        }

        // ───────── 강탈 ─────────
        private IEnumerator RunSeize()
        {
            Directory.CreateDirectory(_outDir);
            Status("seize start");
            float t0 = Time.realtimeSinceStartup;
            while ((BattleSetup.Instance == null || TurnManager.Instance == null || SeizeMainManager.Instance == null
                    || TurnManager.Instance.CurrentTeam != Team.Player || TurnManager.Instance.IsBusy
                    || SequenceManager.Instance.IsPlaying) && Time.realtimeSinceStartup - t0 < 25f)
                yield return null;
            yield return Wait(1.5f);
            var seize = SeizeMainManager.Instance;
            GUnit hero = seize.mainUnit;
            if (hero == null) { Status("no hero"); Finish(); yield break; }
            UnitDataSO foeData = SceneClipRecorderHook.AllUnits().FirstOrDefault(u => u.unitName == "백설공주");
            var strength = AssetDatabase.LoadAssetAtPath<AbstractStatusSO>("Assets/00_WorkFolder/PAP/00_GameModule/SO/StatusData/Strength.asset");

            // 1) 강탈 모드 켜기 / 2) 대상 호버 / 3) 강탈 모드 끄기
            yield return Reset(hero, foeData, null);
            StartCapture("SeizeOn");
            yield return Wait(0.3f);
            seize.InteractSkill().Forget();
            yield return Wait(1.6f);
            yield return StopCapture("SeizeOn");

            SkillView sv = FindTarget<SkillView>();
            StartCapture("SeizeHover");
            yield return Wait(0.3f);
            if (sv != null) { Pointer(sv.gameObject, ExecuteEvents.pointerEnterHandler); sv.HoverEffect(); }
            else Status("no skill view for hover");
            yield return Wait(1.6f);
            if (sv != null) { sv.UnHoverEffect(); Pointer(sv.gameObject, ExecuteEvents.pointerExitHandler); }
            yield return Wait(0.4f);
            yield return StopCapture("SeizeHover");

            StartCapture("SeizeOff");
            yield return Wait(0.3f);
            seize.InteractSkill().Forget();
            yield return Wait(1.6f);
            yield return StopCapture("SeizeOff");

            // 4) 스킬 강탈 (사슬 꽂힘 → 끌어오기 → 획득)
            yield return SeizeClip("SeizeSkill", hero, foeData, null, () => FindTarget<SkillView>());
            // 5) 공격력 / 6) 체력 / 7) 상태효과
            yield return SeizeClip("SeizeDamage", hero, foeData, null, () => FindTarget<DamageUI>());
            yield return SeizeClip("SeizeHealth", hero, foeData, null, () => FindTarget<HealthBarUI>());
            yield return SeizeClip("SeizeStatus", hero, foeData, strength, () => FindTarget<StatusIconView>());
            Status("done");
            Finish();
        }

        private IEnumerator SeizeClip(string name, GUnit hero, UnitDataSO foeData, AbstractStatusSO status, Func<MonoSeize> find)
        {
            Status($"rec {name}");
            yield return Reset(hero, foeData, status);
            var seize = SeizeMainManager.Instance;
            MonoSeize target = find();
            if (target == null) { Status($"no target {name}"); yield break; }
            seize.InteractSkill().Forget();
            yield return Wait(1.4f);
            StartCapture(name);
            yield return Wait(0.3f);
            Pointer(target.gameObject, ExecuteEvents.pointerEnterHandler);
            yield return Wait(0.3f);
            target.SelectSeize();
            yield return Wait(0.6f);
            float t = 0f;
            while (seize.SeizeMotion && t < 8f) { t += Time.deltaTime; yield return null; }
            yield return WaitSequence(6f);
            yield return Wait(1.6f);
            yield return StopCapture(name);
            if (seize.CurrentEnable) { seize.InteractSkill().Forget(); yield return Wait(1.2f); }
        }

        // 적을 새로 세우고 사슬 수와 체력을 채운다
        private IEnumerator Reset(GUnit hero, UnitDataSO foeData, AbstractStatusSO status)
        {
            foreach (var u in TurnManager.Instance.GetUnits().Concat(TurnManager.Instance.GetDeadUnits()).ToList())
                if (u != hero) TurnManager.Instance.CleanupUnit(u);
            yield return null;
            GUnit foe = null;
            try { if (foeData != null) foe = BattleSetup.Instance.CreateUnit(foeData, Team.Enemy); }
            catch (Exception e) { Status("spawn fail: " + e.Message); }
            var data = BattleSetup.Instance.GameData;
            for (int i = 0; i < data.currentChainCount.Length; i++) data.currentChainCount[i] = 2;
            foreach (var u in TurnManager.Instance.GetUnits())
            {
                if (u == foe && status != null) u.AddStatusInstance(status, 3);
                if (SequenceManager.Instance.UnitViews.TryGetValue(u, out var view))
                    SequenceManager.Instance.Append(new RefreshStatusAction(view.StatusFrameView, u.StatusInstances));
            }
            SequenceManager.Instance.Play().Forget();
            yield return WaitSequence(5f);
            yield return Wait(0.8f);
        }

        private static T FindTarget<T>() where T : MonoSeize =>
            FindObjectsByType<T>(FindObjectsSortMode.None).FirstOrDefault(s => s.isActiveAndEnabled && s.CanSeizeNow());

        private void Finish()
        {
            Time.captureFramerate = 0;
            EditorApplication.ExitPlaymode();
            Destroy(gameObject);
        }

        private IEnumerator WaitSequence(float timeout)
        {
            float t = 0f;
            yield return null;
            while (SequenceManager.Instance != null && SequenceManager.Instance.IsPlaying && t < timeout) { t += Time.deltaTime; yield return null; }
        }

        private IEnumerator Wait(float seconds)
        {
            float t = 0f;
            while (t < seconds) { t += Time.deltaTime; yield return null; }
        }

        // ───────── 녹화 ─────────
        private void StartCapture(string name)
        {
            _frameDir = Path.Combine(_outDir, "_frames_" + name);
            if (Directory.Exists(_frameDir)) Directory.Delete(_frameDir, true);
            Directory.CreateDirectory(_frameDir);
            _frame = 0;
            _capturing = true;
            StartCoroutine(CaptureLoop(_frameDir));
        }

        private IEnumerator StopCapture(string name)
        {
            _capturing = false;
            yield return null;
            yield return null;
            Encode(name);
        }

        private IEnumerator CaptureLoop(string dir)
        {
            var eof = new WaitForEndOfFrame();
            while (_capturing)
            {
                yield return eof;
                if (!_capturing) break;
                Texture2D full = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(dir, $"f{_frame:D5}.jpg"), full.EncodeToJPG(92));
                Destroy(full);
                _frame++;
            }
        }

        private void Encode(string name)
        {
            string mp4 = Path.Combine(_outDir, name + ".mp4");
            if (string.IsNullOrEmpty(_ffmpeg) || !File.Exists(_ffmpeg)) { Status($"frames {name}={_frame} (no ffmpeg)"); return; }
            var psi = new ProcessStartInfo(_ffmpeg,
                $"-y -loglevel error -framerate {Fps} -i \"{Path.Combine(_frameDir, "f%05d.jpg")}\" " +
                $"-vf scale={OutW}:-2:flags=lanczos -c:v libx264 -pix_fmt yuv420p -crf 26 -preset slow -movflags +faststart \"{mp4}\"")
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true };
            using var p = Process.Start(psi);
            string err = p.StandardError.ReadToEnd();
            p.WaitForExit();
            if (p.ExitCode == 0) { Directory.Delete(_frameDir, true); Status($"ok {name} frames={_frame}"); }
            else Status($"ffmpeg fail {name}: {err}");
        }
    }
}
#endif
