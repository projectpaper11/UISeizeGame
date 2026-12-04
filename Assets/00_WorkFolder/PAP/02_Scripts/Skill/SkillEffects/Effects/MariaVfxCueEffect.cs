using System;
using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.Effect.Units;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using Cysharp.Threading.Tasks;
using Seize.Audio;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.SkillEffects.Effects
{
    [Serializable]
    public class MariaVfxCueEffect : AbstractSkillEffect
    {
        public MariaBattleVfx.Cue cue;
        public Material material;
        public Texture2D artwork;
        public Texture2D brushBurst;
        public AudioClip skillSound;
        public bool reverse;
        [Min(0)] public float wait;

        public override bool Apply(EffectContext context)
        {
            var sequence = SequenceManager.Instance;
            if (!material || !artwork || !brushBurst || !sequence.UnitViews.TryGetValue(context.caster, out var caster) ||
                !sequence.UnitViews.TryGetValue(context.target, out var target))
                return true;

            sequence.Append(new CueAction(caster.transform, target.transform, cue, material, artwork, brushBurst, reverse, skillSound));
            if (wait > 0f) sequence.AppendInterval(wait);
            return true;
        }

        private sealed class CueAction : PresentAction
        {
            private readonly Transform caster;
            private readonly Transform target;
            private readonly MariaBattleVfx.Cue cue;
            private readonly Material material;
            private readonly Texture2D artwork;
            private readonly Texture2D brushBurst;
            private readonly bool reverse;
            private readonly AudioClip skillSound;

            public CueAction(Transform caster, Transform target, MariaBattleVfx.Cue cue, Material material, Texture2D artwork,
                Texture2D brushBurst, bool reverse, AudioClip skillSound)
            {
                this.caster = caster;
                this.target = target;
                this.cue = cue;
                this.material = material;
                this.artwork = artwork;
                this.brushBurst = brushBurst;
                this.reverse = reverse;
                this.skillSound = skillSound;
            }

            public override UniTask Play(SequenceManager sequence)
            {
                if (!caster || !target) return UniTask.CompletedTask;

                Vector3 origin = caster.position + Vector3.up * 1.03f;
                Vector3 destination = target.position + Vector3.up * 0.94f;
                float facing = target.position.x < caster.position.x ? -1f : 1f;

                if (cue is MariaBattleVfx.Cue.ChainLash or MariaBattleVfx.Cue.CurseSeal)
                {
                    var portrait = GetPortrait(caster);
                    if (cue == MariaBattleVfx.Cue.ChainLash)
                    {
                        if (portrait)
                        {
                            var bounds = portrait.bounds;
                            origin.x = bounds.center.x + facing * bounds.extents.x * 0.83f;
                            origin.y = Mathf.Lerp(bounds.min.y, bounds.max.y, 0.73f);
                        }
                        else
                        {
                            origin += new Vector3(facing * 1.50f, 0.55f, 0f);
                        }
                    }
                    else
                    {
                        origin.y = portrait ? portrait.bounds.min.y + 0.35f : caster.position.y - 1.35f;
                        var targetPortrait = GetPortrait(target);
                        destination.y = targetPortrait ? targetPortrait.bounds.min.y + 0.38f : target.position.y - 1.2f;
                    }
                }
                else if (cue == MariaBattleVfx.Cue.FeatherFlight)
                {
                    origin += new Vector3(facing * 0.82f, 0.52f, 0f);
                }

                else if (cue == MariaBattleVfx.Cue.WhitewingRelease)
                {
                    var portrait = GetPortrait(caster);
                    if (portrait)
                    {
                        var bounds = portrait.bounds;
                        origin.x = bounds.center.x;
                        origin.y = bounds.center.y + bounds.extents.y * 0.22f;
                    }
                }

                else if (cue is MariaBattleVfx.Cue.DawnSpear or MariaBattleVfx.Cue.EndOfBirth)
                {
                    var portrait = GetPortrait(caster);
                    if (portrait)
                    {
                        var bounds = portrait.bounds;
                        origin.x = bounds.center.x;
                        origin.y = bounds.center.y + bounds.extents.y * (cue == MariaBattleVfx.Cue.EndOfBirth ? 0.52f : 0.28f);
                    }
                }

                Transform finalBossModel = null;
                if (cue is MariaBattleVfx.Cue.DawnSpear or MariaBattleVfx.Cue.BlackSun
                    or MariaBattleVfx.Cue.FallingOmen or MariaBattleVfx.Cue.EndOfBirth)
                {
                    var rig = caster.GetComponentInChildren<FinalBossOpenEvents>();
                    if (rig) finalBossModel = rig.transform;
                }

                MariaBattleVfx.Spawn(cue, material, artwork, brushBurst, origin, destination, reverse, finalBossModel);
                if (skillSound && SeizeAudio.Instance)
                    SeizeAudio.Instance.PlaySkillSound(skillSound, .8f);
                return UniTask.CompletedTask;
            }

            private static SpriteRenderer GetPortrait(Transform unit)
            {
                var profile = unit.GetComponentInChildren<UnitProfile>();
                return profile ? profile.PortraitRenderer : null;
            }

        }
    }
}
