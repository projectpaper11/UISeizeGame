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
        [Tooltip("적 차례 시작. 아군 차례 소리를 낮고 무겁게 튼다")]
        public AudioClip enemyTurnStart;
        public AudioClip skillDenied;
        public AudioClip unitDeath;
        public AudioClip unitVanish;
        [Header("Battle UI")]
        [Tooltip("아군·적을 눌러 스킬·패시브 창이 열릴 때")]
        public AudioClip uiWindowOpen;
        [Tooltip("스킬을 골랐을 때")]
        public AudioClip uiSkillSelect;
        [Header("Seize Chain")]
        [Tooltip("사슬이 '촤르르 칭칭칭' 부딪히는 소리. 첫 사슬이 걸릴 때·강탈 모드를 켜고 끌 때")]
        public AudioClip seizeRattle;
        [Tooltip("'칭' 하는 쇠 소리. 나머지 사슬이 걸릴 때·안착할 때")]
        public AudioClip seizeClink;
        [Tooltip("끌어오는 동안 반복되는 사슬 끌리는 소리")]
        public AudioClip seizePull;
        public AudioClip seizeGainSkill;
        public AudioClip seizeGainStatus;
        public AudioClip seizeGainHealth;
        public AudioClip seizeGainAttack;
        public AudioClip seizeGainCost;
        [Header("Select Scene Effects")]
        public AudioClip selectChainSlide;
        [Tooltip("사슬이 흘러내리는 동안 이음매 없이 반복되는 소리")]
        public AudioClip selectChainFlow;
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
