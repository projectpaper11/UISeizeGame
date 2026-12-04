using System;
using System.Threading;
using _00_WorkFolder.PAP._02_Scripts.Factory;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Task = System.Threading.Tasks.Task;

namespace _00_WorkFolder.KJS._00.Scripts.AudioManager
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager instance;
        private AudioSource bgmSource;
        public AudioSource BgmSource => bgmSource;
        [SerializeField] private BgmSO bgmData;
        [SerializeField] private SfxSO sfxData;
        [SerializeField] GameObject sfxPrefab;
        CancellationToken cancellationToken = new CancellationToken();
        
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
    
                bgmSource = GetComponent<AudioSource>();
                bgmSource.playOnAwake = false;
                bgmSource.loop = true;
                bgmData?.Init();
                sfxData?.Init();
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            bgmData?.Init();
            sfxData?.Init();
            SyncMainMenuMusic();
        }

        public void SyncMainMenuMusic()
        {
            var settings = Resources.Load<Seize.Audio.SeizeAudioConfig>("SeizeAudioConfig");
            if (settings == null || bgmSource == null) return;
            bgmSource.outputAudioMixerGroup = settings.bgmGroup;
            if (!IsMenuMusicScene())
            {
                bgmSource.Stop();
                return;
            }
            if (settings.mainMenuMusic == null || bgmData == null) return;
            bgmData.Init();
            bgmData.bgmClipDict[settings.mainMenuMusic.name] = settings.mainMenuMusic;
            if (bgmSource.isPlaying && bgmSource.clip == settings.mainMenuMusic) return;
            PlayBGM(new BgmData(settings.mainMenuMusic.name, settings.menuVolume, 1f));
        }

        private static bool IsMenuMusicScene() =>
            SceneManager.GetActiveScene().name is "MainMenu" or "Seungchun";

        public void PlayBGM(BgmData bgm)
        {
            if (Seize.Audio.SeizeAudio.MainMenuMusicOnly && !IsMenuMusicScene()) return;
            if (string.IsNullOrEmpty(bgm.BGMName) ||
                !bgmData.bgmClipDict.TryGetValue(bgm.BGMName, out AudioClip clip))
            {
                Debug.LogWarning($"등록되지 않은 BGM 이름: '{bgm.BGMName}'", this);
                return;
            }
    
            bgmSource.Stop();
            bgmSource.clip = clip;
            bgmSource.pitch = bgm.Pitch;
            bgmSource.volume = bgm.Volume;
            bgmSource.Play();
        }

        public async void PlaySFX(SfxData sfx)
        {
            if (string.IsNullOrEmpty(sfx.SfxName) || !sfxData.sfxDict.TryGetValue(sfx.SfxName, out AudioClip clip))
            {
                Debug.LogWarning($"등록되지 않은 SFX 이름: '{sfx.SfxName}'", this);
                return;
            }
            
            GameObject sfxPrefab = Instantiate(this.sfxPrefab, gameObject.transform);
            AudioSource source = sfxPrefab.GetComponent<AudioSource>();
            source.clip = clip;
            if (Seize.Audio.SeizeAudio.Instance) source.outputAudioMixerGroup = Seize.Audio.SeizeAudio.Instance.SfxGroup;
            source.pitch = sfx.Pitch;
            source.volume = sfx.Volume;
            source.Play();
            await Task.Delay((int)(clip.length * 1000) + 1000);
            Destroy(sfxPrefab);
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }
        


    }
}
