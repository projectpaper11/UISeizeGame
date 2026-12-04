using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Seize.Audio
{
    [CreateAssetMenu(menuName = "Seize/Audio Configuration")]
    public sealed class SeizeAudioConfig : ScriptableObject
    {
        public AudioMixerGroup sfxGroup;
        public AudioMixerGroup bgmGroup;
        public AudioClip mainMenuMusic;
        public AudioClip defeatLoop;
        public AudioClip victory;
        [Header("Battle Effects")]
        public AudioClip allyTurnStart;
        public AudioClip skillDenied;
        public AudioClip unitDeath;
        public AudioClip unitVanish;
        [Header("Select Scene Effects")]
        public AudioClip selectChainSlide;
        public AudioClip selectFrameCatch;
        public AudioClip selectChainRattle;
        public AudioClip selectChainImpact;
        public AudioClip selectChainBreak;
        public AudioClip selectFrameFall;
        [Header("Playback")]
        public bool mainMenuMusicOnly = true;
        [Range(0, 1)] public float menuVolume = .5f;
        [Range(0, 1)] public float defeatVolume = .45f;
        [Min(.01f)] public float defeatFadeSeconds = .8f;
        [Range(0, 1)] public float defeatedSoundLevel = .12f;
    }
}
