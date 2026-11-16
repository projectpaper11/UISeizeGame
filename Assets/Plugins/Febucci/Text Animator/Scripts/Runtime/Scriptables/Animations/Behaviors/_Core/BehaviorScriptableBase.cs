using Febucci.UI.Core;
using Scriptables.Animations._Core;
using Febucci.UI.Effects;
using Febucci.UI;

namespace Scriptables.Animations.Behaviors._Core
{
    /// <summary>
    /// Base class for animating letters in Text Animator
    /// </summary>
    public abstract class BehaviorScriptableBase : AnimationScriptableBase
    {
        public override float GetMaxDuration() => -1; //infinite
        public override bool CanApplyEffectTo(CharacterData character, TAnimCore animator) => true;
    }

}