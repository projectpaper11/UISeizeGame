using System.Collections;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using Cysharp.Threading.Tasks;
using DG.Tweening;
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

        // 강탈 사슬 소리: 첫 사슬이 걸릴 때 '촤르르 칭칭칭', 나머지 사슬마다 '칭', 끌어오는 동안 사슬 끌림, 안착할 때 '칭' 한 번
        // 두 소리 모두 시작하자마자 터지게 잘라 둬서 걸리는 순간에 바로 틀면 맞는다
        private const float SkillGainLeadIn = .35f;   // Seize_Gain_Skill 앞쪽 무음
        private const float SeizeVolume = .8f;
        private const float PullFadeOut = .15f;       // 획득 소리가 날 때 끌어오기 소리를 줄이는 시간
        private const float HookVolume = .8f;
        private const float TingVolume = .5f;         // 나머지 사슬은 첫 '촤르르' 밑에 깔리게
        private const float TingPitchMin = .95f;      // 사슬마다 음높이를 조금씩 달리해 '칭칭칭' 하고 갈라져 들리게
        private const float TingPitchMax = 1.25f;
        private const float LandTingPitch = .8f;      // 안착은 조금 낮고 묵직하게
        private const float LandTingVolume = .9f;
        private const float ModeOnPitch = 1.1f;       // 모드 켜기는 밝게, 끄기는 낮게
        private const float ModeOffPitch = .85f;
        private const float ModeVolume = .7f;
        private const int TingVoices = 6;             // 사슬 여러 개가 거의 동시에 걸려도 서로 끊지 않게
        private const float VictoryVolume = .45f;     // 승리 Impact(펑)는 원본이 커서 팡파레보다 낮춘다
        private const float EnemyTurnPitch = .8f;     // 적 차례는 아군 차례 소리를 낮고 무겁게
        private const float EnemyTurnVolume = .75f;
        private const float WindowOpenVolume = .5f;   // 창 열기·스킬 선택은 자주 나니 약하게
        private const float SkillSelectVolume = .3f;
        private const float FlowVolume = .45f;        // 선택 씬: 사슬이 흘러내리는 동안 계속 '스르르륵'
        private const float FlowFadeIn = .2f;
        private const float FlowFadeOut = .12f;       // 마지막 프레임이 걸리면 짧게 끊어 '덜컥'만 남긴다
        private const float BreakVolume = .45f;       // 사슬이 끊길 때 강탈 사슬 소리를 낮게
        private const float BreakPitchMin = .8f;
        private const float BreakPitchMax = .95f;
        private const float HoverRattleVolume = .35f; // 선택 씬 마우스 올림: 강탈 사슬 소리를 약하게, 음높이는 조금씩 다르게
        private const float HoverPitchMin = .95f;
        private const float HoverPitchMax = 1.1f;
        private AudioSource seizePull, seizeGain, selectSlide;
        private readonly AudioSource[] tings = new AudioSource[TingVoices];
        private int nextTing;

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
            seizePull = NewSource("Seize Pull", true);
            seizeGain = NewSource("Seize Gain", false);
            seizePull.outputAudioMixerGroup = seizeGain.outputAudioMixerGroup = config.sfxGroup;
            for (int i = 0; i < TingVoices; i++)
            {
                tings[i] = NewSource("Seize Ting " + i, false);
                tings[i].outputAudioMixerGroup = config.sfxGroup;
            }
            // 미리 불러오지 않는 클립이라 첫 재생이 늦지 않게 올려 둔다
            if (config.seizePull) config.seizePull.LoadAudioData();
            skillSounds = NewSource("Skill Effects", false);
            skillSounds.outputAudioMixerGroup = config.sfxGroup;
            selectSounds = NewSource("Select Effects", false);
            selectSounds.outputAudioMixerGroup = config.sfxGroup;
            selectSlide = NewSource("Select Chain Flow", true);
            selectSlide.outputAudioMixerGroup = config.sfxGroup;
            if (config.selectChainFlow) config.selectChainFlow.LoadAudioData();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        // 첫 사슬이 걸리는 순간
        public void PlaySeizeHook() => PlayVoice(config.seizeRattle, 1f, HookVolume);

        // 나머지 사슬 하나가 걸리는 순간
        public void PlaySeizeTing() => PlayVoice(config.seizeClink, Random.Range(TingPitchMin, TingPitchMax), TingVolume);

        public void PlaySeizeMode(bool on) => PlayVoice(config.seizeRattle, on ? ModeOnPitch : ModeOffPitch, ModeVolume);

        public void PlaySeizePull() => PlaySeize(seizePull, config.seizePull, 0f);

        public void PlaySeizeGain(SeizeType type)
        {
            PlayVoice(config.seizeClink, LandTingPitch, LandTingVolume);
            seizePull.DOKill();
            if (seizePull.isPlaying)
                seizePull.DOFade(0f, PullFadeOut).OnComplete(seizePull.Stop).ToUniTask().Forget();

            AudioClip clip = type switch
            {
                SeizeType.statusEffect => config.seizeGainStatus,
                SeizeType.health => config.seizeGainHealth,
                SeizeType.damage => config.seizeGainAttack,
                SeizeType.cost => config.seizeGainCost,
                _ => config.seizeGainSkill,
            };
            PlaySeize(seizeGain, clip, clip == config.seizeGainSkill ? SkillGainLeadIn : 0f);
        }

        private void PlaySeize(AudioSource source, AudioClip clip, float startAt)
        {
            if (!clip) return;
            source.DOKill();
            source.clip = clip;
            source.volume = SeizeVolume * duck;
            source.time = Mathf.Min(startAt, clip.length - .01f);
            source.Play();
        }

        private void PlayVoice(AudioClip clip, float pitch, float volume)
        {
            if (!clip) return;
            AudioSource source = tings[nextTing];
            nextTing = (nextTing + 1) % TingVoices;
            source.clip = clip;
            source.pitch = pitch;
            source.volume = volume * duck;
            source.Play();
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
            seizePull.DOKill();
            seizePull.Stop();   // 반복 재생이라 강탈 도중 씬이 바뀌어도 남지 않게
            skillSounds.Stop();
            selectSounds.Stop();
            selectSlide.DOKill();
            selectSlide.Stop();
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
            PlayFeel(config.victory, VictoryVolume, 0);
        }

        public void PlayStatusActivation(AudioClip clip) => PlayFeel(clip, .5f, 0);

        public void PlayAllyTurnStart() => PlayFeel(config.allyTurnStart, .8f, 0);
        public void PlayEnemyTurnStart() => PlayFeel(config.enemyTurnStart, EnemyTurnVolume, 0, EnemyTurnPitch);
        public void PlayWindowOpen() => PlayVoice(config.uiWindowOpen, 1f, WindowOpenVolume);
        public void PlaySkillSelect() => PlayVoice(config.uiSkillSelect, 1f, SkillSelectVolume);
        public void PlaySkillDenied() => PlayFeel(config.skillDenied, .8f, 0);
        public void PlayUnitDeath() => PlayFeel(config.unitDeath, .8f, 0);
        public void PlayUnitVanish() => PlayFeel(config.unitVanish, .8f, 0);

        internal void PlaySelectChainSlide() => PlaySelectSound(config.selectChainSlide, .45f);
        internal void PlaySelectFrameCatch() => PlaySelectSound(config.selectFrameCatch, .6f);
        internal void PlaySelectChainRattle() => PlaySelectSound(config.selectChainRattle, .4f);
        internal void PlaySelectChainImpact() => PlaySelectSound(config.selectChainImpact, .55f);
        internal void PlaySelectChainBreak() => PlaySelectSound(config.selectChainBreak, .45f);
        internal void PlaySelectFrameFall() => PlaySelectSound(config.selectFrameFall, .45f);

        internal void PlaySelectHover() =>
            PlayVoice(config.seizeRattle, Random.Range(HoverPitchMin, HoverPitchMax), HoverRattleVolume);

        internal void PlaySelectBreak() =>
            PlayVoice(config.seizeRattle, Random.Range(BreakPitchMin, BreakPitchMax), BreakVolume);

        // 선택 씬에 사슬이 흘러내리는 동안 하나로 이어지는 '스르르륵'. 프레임들은 그 위로 차례로 '덜컥' 걸린다
        internal void StartSelectFlow()
        {
            AudioClip clip = config.selectChainFlow;
            if (!clip) return;
            selectSlide.DOKill();
            selectSlide.clip = clip;
            selectSlide.volume = 0f;
            selectSlide.Play();
            selectSlide.DOFade(FlowVolume * duck, FlowFadeIn).ToUniTask().Forget();
        }

        internal void StopSelectFlow()
        {
            if (!selectSlide.isPlaying) return;
            selectSlide.DOKill();
            selectSlide.DOFade(0f, FlowFadeOut).OnComplete(selectSlide.Stop).ToUniTask().Forget();
        }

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

        private void PlayFeel(AudioClip clip, float volume, float delay, float pitch = 1f)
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
                MinPitch = pitch,
                MaxPitch = pitch,
                Timing = new MMFeedbackTiming()
            };
            sound.Timing.InitialDelay = Mathf.Max(0, delay);
            player.AddFeedback(sound);
            host.SetActive(true);
            player.Initialization();
            player.PlayFeedbacks();
            StartCoroutine(Cleanup(host, clip.length / pitch + delay + .25f));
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
