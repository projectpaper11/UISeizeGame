using Febucci.UI.Core;
using Scriptables.Styles;
using Scriptables.Animations._Core;
using Febucci.UI.Effects;
using Febucci.UI;
using Scriptables.Animations.Appearances._Core;
using Scriptables.Animations.Appearances.Built_in;

namespace Scriptables.Animations._Core
{
    /// <summary>
    /// Contains animations that will be recognized and used by Text Animator
    /// </summary>
    [System.Serializable]
    [UnityEngine.CreateAssetMenu(fileName = "Animations Database", menuName = "Text Animator/Animations/Create Animations Database", order = 100)]
    public class AnimationsDatabase : Database<AnimationScriptableBase>
    {
        
    }
}