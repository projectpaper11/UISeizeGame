using MainSystems.ScriptSystem.Graph;
using MainSystems.WriteSystem;
using UnityEngine;
using Febucci.UI;
using UnityEngine.UI;
using DG.Tweening;

namespace _00_WorkFolder.PAP._02_Scripts.Tutorials
{
    public class TutorialMain2 : MonoBehaviour
    {
        [SerializeField] private CutsceneCommandHandler commandHandler;

        [Header("Cutscenes")]
        [SerializeField] private Image titleImage;
        [SerializeField] private CanvasGroup titleGroup;
        [SerializeField] private TypewriterByCharacter writer;

        private void Start()
        {
            Sequence seq = DOTween.Sequence();
            seq.Append(titleImage.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 3f));
            seq.Append(titleGroup.DOFade(0f, 1f));
        }

        private void HandleOnEndCutscene()
        {
            writer.ShowText("대상을 강탈 하세요.");
        }
    }
}
