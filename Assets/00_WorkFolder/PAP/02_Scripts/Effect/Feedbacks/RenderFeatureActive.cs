using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _00_WorkFolder.PAP._02_Scripts.Effect.Feedbacks
{
    public class RenderFeatureActive : MonoBehaviour
    {
        [SerializeField] private ScriptableRendererFeature feature;

        public void SetFeatureActive(bool active)
        {
            if (feature == null) return;
            feature.SetActive(active);
        }
    }
}