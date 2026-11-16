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
    [CreateAssetMenu(menuName = "Text Animator/Animations/Behaviors/Swing", fileName = "Swing Behavior")]
    [EffectInfo("swing", EffectCategory.Behaviors)]
    [DefaultValue(nameof(baseAmplitude), 22.74f)]
    [DefaultValue(nameof(baseFrequency), 3.65f)]
    [DefaultValue(nameof(baseWaveSize), .171f)]
    public sealed class SwingBehavior : BehaviorScriptableSine
    {
        public override void ApplyEffectTo(ref Core.CharacterData character, TAnimCore animator)
        {           
            character.current.positions.RotateChar(Mathf.Cos(animator.time.timeSinceStart * frequency + character.index * waveSize) * amplitude);
        }
    }
}