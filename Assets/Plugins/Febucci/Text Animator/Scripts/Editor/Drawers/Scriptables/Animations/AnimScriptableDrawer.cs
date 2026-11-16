using Febucci.UI.Effects;
using UnityEditor;
using Scriptables.Animations._Core;

namespace Febucci.UI.Core
{
    [CustomEditor(typeof(AnimationScriptableBase), true)]
    class AnimScriptableDrawer : Editor
    {
        GenericSharedDrawer drawer = new GenericSharedDrawer(true);
        public override void OnInspectorGUI()
        {
            drawer.OnInspectorGUI(serializedObject);
        }
    }
}