using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class DefeatSystem : MonoBehaviour
    {
        [SerializeField] private ScriptableRendererData rendererData;
        [SerializeField] private CanvasGroup defeatCanvasGroup;
        [SerializeField] private TextMeshProUGUI defeatMentText;
        private Sequence _seq;
        private const string FeatureName = "GlitchEffect";
        private ScriptableRendererFeature _feature;

        private readonly string[] _defeatMent = new string[]
        {
            "가지고 있는 스킬이나 패시브를 끌어당기면 제거할 수 있습니다.",
            "스킬은 사용하면 턴 동안 비용이 증가합니다.",
            "상황에 따라 체력이나 공격력도 빼앗을 수 있습니다.",
            
        };

        private void Awake()
        {
            if (rendererData == null) return;
            foreach (ScriptableRendererFeature feature in rendererData.rendererFeatures)
            {
                if (feature != null && feature.name == FeatureName)
                {
                    _feature = feature;
                    break;
                }
            }
        }

        public void OpenDefeatFrame()
        {
            if (Seize.Audio.SeizeAudio.Instance) Seize.Audio.SeizeAudio.Instance.BeginDefeat();
            defeatMentText.SetText(_defeatMent[Random.Range(0, _defeatMent.Length)]);
            if (_feature != null) _feature.SetActive(true);
            defeatCanvasGroup.blocksRaycasts = true;
            _seq = DOTween.Sequence();
            _seq.Append(defeatCanvasGroup.DOFade(1f, 0.5f));
            _seq.Play();
        }

        private void OnDestroy()
        {
            if (_feature != null) _feature.SetActive(false);
            _seq?.Kill();
        }
    }
}