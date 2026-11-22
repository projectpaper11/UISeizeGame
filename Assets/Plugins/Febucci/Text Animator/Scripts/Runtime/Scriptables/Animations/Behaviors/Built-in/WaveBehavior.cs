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
    [CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Wave", fileName = "Wave Behavior")]
    [EffectInfo("wave", EffectCategory.Behaviors)]
    [DefaultValue(nameof(baseAmplitude), 7.27f)]
    [DefaultValue(nameof(baseFrequency), 4f)]
    [DefaultValue(nameof(baseWaveSize), .4f)]
    public sealed class WaveBehavior : BehaviorScriptableSine
    {
        public override void ApplyEffectTo(ref Core.CharacterData character, TAnimCore animator)
        {
            character.current.positions.MoveChar(
                Vector3.up * Mathf.Sin(animator.time.timeSinceStart * frequency + character.index * waveSize) 
                * amplitude * character.uniformIntensity);
        }
    }

}