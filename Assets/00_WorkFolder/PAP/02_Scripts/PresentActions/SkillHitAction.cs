using System;
using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using MoreMountains.Feedbacks;
using Seize.Audio;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _00_WorkFolder.PAP._02_Scripts.PresentActions
{
    internal sealed class SkillHitAction : PresentAction
    {
        private readonly UnitView target;
        private readonly UnitView caster;
        private readonly MMF_Player feedback;
        private readonly bool directional;
        private readonly SkillImpactStyle style;
        private readonly float strength;
        private readonly bool guarded;
        private readonly AudioClip impactSound;

        internal SkillHitAction(UnitView target, UnitView caster, MMF_Player feedback, bool directional,
            SkillImpactStyle style, float strength, bool guarded, AudioClip impactSound = null)
        {
            this.target = target;
            this.caster = caster;
            this.feedback = feedback;
            this.directional = directional;
            this.style = style;
            this.strength = strength;
            this.guarded = guarded;
            this.impactSound = impactSound;
        }

        public override UniTask Play(SequenceManager sequence)
        {
            if (!target)
                return UniTask.CompletedTask;

            Vector2 direction = caster ? target.transform.position - caster.transform.position : Vector2.right;
            direction = direction.sqrMagnitude > 0.0025f ? direction.normalized : Vector2.right;
            float heading = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = directional ? Quaternion.Euler(0f, 0f, heading - 90f) : Quaternion.identity;

            float cameraForce = guarded ? 0.11f : Mathf.Lerp(0.17f, 0.43f, strength);
            Vector2 kick = new Vector2(direction.x * cameraForce, direction.y * cameraForce - cameraForce * 0.44f);
            MariaCameraImpact.Trigger(kick, Mathf.Lerp(0.17f, 0.28f, strength), 1.55f);

            if (MMFeedbacks.GlobalMMFeedbacksActive)
            {
                PlayBurst(heading);
                PlaySound();
            }
            if (feedback)
                return new FeedbackAction(feedback, target.transform, rotation).Play(sequence);
            return UniTask.CompletedTask;
        }

        private void PlayBurst(float heading)
        {
            var library = SkillImpactLibrary.Instance;
            if (!library)
                return;

            var burst = library.GetBurst(guarded ? SkillImpactStyle.Strike : style);
            if (burst)
            {
                var rotation = Quaternion.Euler(0f, 0f, heading - 34f);
                var effect = Object.Instantiate(burst, target.GetHitPosition(), rotation);
                float scale = Mathf.Lerp(0.73f, 1.32f, strength) * (guarded ? 0.73f : 1f);
                effect.transform.localScale *= scale * (feedback ? 0.87f : 1f);
                effect.PlayImpact(SkillImpactLibrary.GetTint(style, guarded), feedback ? 0.83f : 1f);
            }
        }

        private void PlaySound()
        {
            var audio = SeizeAudio.Instance;
            if (!audio)
                return;

            AudioClip clip = impactSound;
            if (!clip && !HasHitSound(feedback))
            {
                var library = SkillImpactLibrary.Instance;
                if (library)
                    clip = library.GetSound(style, guarded);
            }
            if (clip)
                audio.PlaySkillImpact(clip, Mathf.Lerp(0.61f, 0.88f, strength));
        }

        private static bool HasHitSound(MMF_Player player) =>
            player && player.CanPlay && player.gameObject.activeSelf && player.FeedbacksList != null &&
            player.FeedbacksList.Exists(item => item is { Active: true, Chance: > 0f } &&
                (item switch
                {
                    MMF_Sound sound => sound.MaxVolume > 0f &&
                        (sound.Sfx || Array.Exists(sound.RandomSfx ?? Array.Empty<AudioClip>(), clip => clip)),
                    MMF_MMSoundManagerSound sound => sound.MaxVolume > 0f &&
                        (sound.Sfx || sound.AudioResourceToPlay || sound.SoundDataSO ||
                         Array.Exists(sound.RandomSfx ?? Array.Empty<AudioClip>(), clip => clip)),
                    _ => false
                }));
    }
}
