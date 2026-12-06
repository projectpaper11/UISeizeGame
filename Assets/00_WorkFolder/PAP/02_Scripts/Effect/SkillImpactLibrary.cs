using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Effect
{
    public enum SkillImpactStyle
    {
        Strike,
        Slash,
        Fire,
        Frost,
        Arcane,
        Bleed
    }

    public sealed class SkillImpactLibrary : ScriptableObject
    {
        [SerializeField] private PaintedSkillVfx collision;
        [SerializeField] private PaintedSkillVfx cut;
        [SerializeField] private PaintedSkillVfx spell;
        [SerializeField] private AudioClip strikeSound;
        [SerializeField] private AudioClip slashSound;
        [SerializeField] private AudioClip fireSound;
        [SerializeField] private AudioClip frostSound;
        [SerializeField] private AudioClip spellSound;
        [SerializeField] private AudioClip guardSound;

        private static SkillImpactLibrary instance;
        internal static SkillImpactLibrary Instance =>
            instance ? instance : instance = Resources.Load<SkillImpactLibrary>("SkillImpactLibrary");

        internal PaintedSkillVfx GetBurst(SkillImpactStyle style) => style switch
        {
            SkillImpactStyle.Slash or SkillImpactStyle.Bleed => cut,
            SkillImpactStyle.Fire or SkillImpactStyle.Frost or SkillImpactStyle.Arcane => spell,
            _ => collision
        };

        internal AudioClip GetSound(SkillImpactStyle style, bool guarded) => guarded ? guardSound : style switch
        {
            SkillImpactStyle.Slash or SkillImpactStyle.Bleed => slashSound,
            SkillImpactStyle.Fire => fireSound,
            SkillImpactStyle.Frost => frostSound,
            SkillImpactStyle.Arcane => spellSound,
            _ => strikeSound
        };

        internal static Color GetTint(SkillImpactStyle style, bool guarded)
        {
            if (guarded)
                return new Color32(202, 226, 239, 255);

            return style switch
            {
                SkillImpactStyle.Fire => new Color32(255, 114, 48, 255),
                SkillImpactStyle.Frost => new Color32(104, 220, 255, 255),
                SkillImpactStyle.Arcane => new Color32(194, 139, 255, 255),
                SkillImpactStyle.Bleed => new Color32(234, 68, 92, 255),
                _ => new Color32(246, 235, 217, 255)
            };
        }
    }
}
