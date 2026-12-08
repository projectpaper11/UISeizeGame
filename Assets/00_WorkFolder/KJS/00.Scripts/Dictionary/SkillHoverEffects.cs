using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects;
using _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects;
using _00_WorkFolder.PAP._02_Scripts.SO;
using MoreMountains.Feedbacks;
using UnityEngine;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects.SO;

namespace _00_WorkFolder.KJS._00.Scripts.Dictionary
{
    internal static class SkillHoverEffects
    {
        public static ParticleSystem[] Find(SkillDataSO skill)
        {
            foreach (var effects in new[] { skill.beforeSoloEffects, skill.skillEffects, skill.afterSoloEffects })
            {
                if (effects == null)
                    continue;

                foreach (var effect in effects)
                {
                    foreach (var feedback in FeedbackPlayers(effect))
                    {
                        if (feedback == null)
                            continue;

                        var particles = new List<ParticleSystem>();
                        foreach (var emitter in feedback.GetComponentsInChildren<ParticleSystem>(true))
                            AddEmitter(particles, emitter);
                        if (particles.Count > 0)
                            return particles.ToArray();
                    }
                }
            }

            return System.Array.Empty<ParticleSystem>();
        }

        private static void AddEmitter(List<ParticleSystem> emitters, ParticleSystem emitter)
        {
            if (emitter.GetComponentsInChildren<MonoBehaviour>(true).Length > 0 ||
                !emitter.TryGetComponent<ParticleSystemRenderer>(out var renderer) || !renderer.enabled)
                return;

            foreach (var parent in emitters)
            {
                if (emitter.transform.IsChildOf(parent.transform))
                    return;
            }

            emitters.Add(emitter);
        }

        private static IEnumerable<MMF_Player> FeedbackPlayers(AbstractSkillEffect effect)
        {
            switch (effect)
            {
                case FeedbackEffect feedback:
                    yield return feedback.player;
                    break;
                case FeedbackDirectionEffect direction:
                    yield return direction.player;
                    break;
                case FeedbackTargetEffect target:
                    yield return target.player;
                    break;
                case FeedbackConnectEffect connect:
                    yield return connect.player;
                    break;
                case LoseHealthEffect loseHealth:
                    yield return loseHealth.vfx;
                    break;
                case DamageEffect damage when damage.hits != null:
                    foreach (var hit in damage.hits)
                        if (hit != null)
                            yield return hit.vfx;
                    break;
            }
        }
    }
}
