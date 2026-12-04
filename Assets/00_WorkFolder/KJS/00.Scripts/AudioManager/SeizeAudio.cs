using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Seize.Audio
{
    // A persistent director; clip playback itself uses Feel's Sound feedback.
    public sealed class SeizeAudio : MonoBehaviour
    {
        public static SeizeAudio Instance { get; private set; }
        public static bool MainMenuMusicOnly => Instance && Instance.config.mainMenuMusicOnly;
        public UnityEngine.Audio.AudioMixerGroup SfxGroup => config.sfxGroup;
        public UnityEngine.Audio.AudioMixerGroup BgmGroup => config.bgmGroup;
        private SeizeAudioConfig config;
        private AudioSource defeat;
        private AudioSource skillSounds;
        private AudioSource selectSounds;
        private Coroutine defeatRoutine;
        private bool defeated, victoryPlayed;
        private float duck = 1f;
        private readonly Dictionary<AudioSource, float> duckedSources = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            var settings = Resources.Load<SeizeAudioConfig>("SeizeAudioConfig");
            if (!settings || Instance) return;
            var host = new GameObject("Seize Audio");
            var director = host.AddComponent<SeizeAudio>();
            director.config = settings;
            director.Initialize();
        }

        private void Initialize()
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            defeat = NewSource("Defeat Static Loop", true);
            defeat.outputAudioMixerGroup = config.sfxGroup;
            skillSounds = NewSource("Skill Effects", false);
            skillSounds.outputAudioMixerGroup = config.sfxGroup;
            selectSounds = NewSource("Select Effects", false);
            selectSounds.outputAudioMixerGroup = config.sfxGroup;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private AudioSource NewSource(string label, bool loop)
        {
            var host = new GameObject(label);
            host.transform.SetParent(transform);
            var source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.loop = loop;
            return source;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Additive) return;
            if (defeatRoutine != null) StopCoroutine(defeatRoutine);
            defeatRoutine = null;
            defeat.Stop();
            skillSounds.Stop();
            selectSounds.Stop();
            defeated = false;
            victoryPlayed = false;
            RestoreVolumes();
            foreach (var player in GetComponentsInChildren<MMF_Player>(true)) Destroy(player.gameObject);
            var musicManager = _00_WorkFolder.KJS._00.Scripts.AudioManager.AudioManager.Instance;
            if (musicManager != null) musicManager.SyncMainMenuMusic();
        }

        private void Update()
        {
            if (defeated) ApplyDuck();
        }

        public void PlayVictory()
        {
            if (defeated || victoryPlayed) return;
            victoryPlayed = true;
            PlayFeel(config.victory, .5f, 0);
        }

        public void PlayStatusActivation(AudioClip clip) => PlayFeel(clip, .5f, 0);

        public void PlayTurnStart() => PlayFeel(config.allyTurnStart, .8f, 0);
        public void PlaySkillDenied() => PlayFeel(config.skillDenied, .5f, 0);
        public void PlayUnitDeath() => PlayFeel(config.unitDeath, .5f, 0);
        public void PlayUnitVanish() => PlayFeel(config.unitVanish, .5f, 0);

        internal void PlaySelectChainSlide() => PlaySelectSound(config.selectChainSlide, .45f);
        internal void PlaySelectFrameCatch() => PlaySelectSound(config.selectFrameCatch, .6f);
        internal void PlaySelectChainRattle() => PlaySelectSound(config.selectChainRattle, .4f);
        internal void PlaySelectChainImpact() => PlaySelectSound(config.selectChainImpact, .55f);
        internal void PlaySelectChainBreak() => PlaySelectSound(config.selectChainBreak, .45f);
        internal void PlaySelectFrameFall() => PlaySelectSound(config.selectFrameFall, .45f);

        private void PlaySelectSound(AudioClip clip, float volume)
        {
            if (clip && config.sfxGroup)
                selectSounds.PlayOneShot(clip, volume);
        }

        internal bool CanPlaySkillSoundEarly(MMF_Sound sound) =>
            sound != null && sound.Active && sound.Sfx && config.sfxGroup &&
            sound.SfxAudioMixerGroup == config.sfxGroup &&
            sound.Timing.InitialDelay == 0f && !sound.Timing.RepeatForever &&
            sound.Timing.NumberOfRepeats == 0 && sound.Chance == 100f &&
            sound.MinVolume == sound.MaxVolume && sound.MinPitch == 1f && sound.MaxPitch == 1f;

        internal bool TryPlaySkillSoundEarly(MMF_Sound sound)
        {
            return CanPlaySkillSoundEarly(sound) && PlaySkillSound(sound.Sfx, sound.MinVolume);
        }

        internal bool PlaySkillSound(AudioClip clip, float volume)
        {
            if (!clip || !skillSounds || !config.sfxGroup ||
                !MMFeedbacks.GlobalMMFeedbacksActive || !MMF_Sound.FeedbackTypeAuthorized)
                return false;

            skillSounds.PlayOneShot(clip, volume);
            return true;
        }

        private void PlayFeel(AudioClip clip, float volume, float delay)
        {
            if (!clip || !config.sfxGroup) return;
            var host = new GameObject("SFX " + clip.name);
            host.SetActive(false);
            host.transform.SetParent(transform);
            var player = host.AddComponent<MMF_Player>();
            player.InitializationMode = MMFeedbacks.InitializationModes.Script;
            player.AutoInitialization = false;
            player.AutoPlayOnEnable = player.AutoPlayOnStart = false;
            var sound = new MMF_Sound
            {
                Sfx = clip,
                PlayMethod = MMF_Sound.PlayMethods.Cached,
                SfxAudioMixerGroup = config.sfxGroup,
                SpatialBlend = 0,
                MinVolume = volume,
                MaxVolume = volume,
                MinPitch = 1,
                MaxPitch = 1,
                Timing = new MMFeedbackTiming()
            };
            sound.Timing.InitialDelay = Mathf.Max(0, delay);
            player.AddFeedback(sound);
            host.SetActive(true);
            player.Initialization();
            player.PlayFeedbacks();
            StartCoroutine(Cleanup(host, clip.length + delay + .25f));
        }

        private static IEnumerator Cleanup(GameObject host, float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            if (host) Destroy(host);
        }

        public void BeginDefeat()
        {
            if (defeated) return;
            defeated = true;
            defeatRoutine = StartCoroutine(FadeToDefeat());
        }

        private IEnumerator FadeToDefeat()
        {
            float duration = Mathf.Max(.01f, config.defeatFadeSeconds);
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                duck = Mathf.Lerp(1, config.defeatedSoundLevel, Mathf.SmoothStep(0, 1, t/duration));
                ApplyDuck();
                yield return null;
            }
            duck = config.defeatedSoundLevel;
            ApplyDuck();
            if (config.defeatLoop && config.sfxGroup)
            {
                defeat.clip = config.defeatLoop;
                defeat.volume = 0;
                defeat.Play();
                for (float t = 0; t < .25f; t += Time.unscaledDeltaTime)
                {
                    defeat.volume = config.defeatVolume * Mathf.Clamp01(t/.25f);
                    yield return null;
                }
                defeat.volume = config.defeatVolume;
            }
            defeatRoutine = null;
        }

        private void ApplyDuck()
        {
            foreach (var source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            {
                if (source == defeat) continue;
                if (!duckedSources.ContainsKey(source)) duckedSources.Add(source, source.volume);
                source.volume = duckedSources[source] * duck;
            }
        }

        private void RestoreVolumes()
        {
            foreach (var entry in duckedSources) if (entry.Key) entry.Key.volume = entry.Value;
            duckedSources.Clear();
            duck = 1;
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            RestoreVolumes();
            Instance = null;
        }
    }
}
