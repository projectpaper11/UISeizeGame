using Febucci.UI.Core;
using UnityEngine;
using Scriptables.Animations._Core;
using Scriptables.Animations.Special;
using Scriptables.Animations.Behaviors._Core;
using Scriptables.Animations.Behaviors.Built_in;
using Febucci.UI.Effects;
using Febucci.UI;
using Scriptables.Animations.Appearances.Built_in;

namespace Scriptables.Animations.Behaviors.Built_in
{
    [UnityEngine.Scripting.Preserve]
    [CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Dangle", fileName = "Dangle Behavior")]
    [EffectInfo("dangle", EffectCategory.Behaviors)]
    [DefaultValue(nameof(baseAmplitude), 7.87f)]
    [DefaultValue(nameof(baseFrequency), 3.37f)]
    [DefaultValue(nameof(baseWaveSize), .306f)]
    public sealed class DangleBehavior : BehaviorScriptableSine
    {
        public bool anchorBottom;
        float sin;

        int targetIndex1;
        int targetIndex2;

        public override void ResetContext(TAnimCore animator)
        {
            base.ResetContext(animator);

            //bottom
            if (anchorBottom)
            {
                targetIndex1 = 1;
                targetIndex2 = 2;
            }
            else
            {
                targetIndex1 = 0;
                targetIndex2 = 3;
            }
        }

        public override void ApplyEffectTo(ref Core.CharacterData character, TAnimCore animator)
        {

            sin = Mathf.Sin(frequency * animator.time.timeSinceStart + character.index * waveSize) * amplitude * character.uniformIntensity;

            //moves one side (top or bottom) torwards one direction
            character.current.positions[targetIndex1] += Vector3.right * sin;
            character.current.positions[targetIndex2] += Vector3.right * sin;
        }
    }
}