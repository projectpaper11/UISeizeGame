using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class TurnPassUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI turnCountText;
        private Sequence _seq;
        public void PassTurnCount(int currentTurn)
        {
            turnCountText.SetText(currentTurn.ToString());
            _seq = DOTween.Sequence();
            transform.position = new Vector3(0f, -9f, 0f);
            _seq.Append(transform.DOMove(Vector3.zero, 0.25f)).SetEase(Ease.OutSine);
            _seq.Append(transform.DOMove(new Vector3(0,1f,0),1f)).SetEase(Ease.InSine);
            _seq.Append(transform.DOMove(new Vector3(0,9f,0), 0.25f)).SetEase(Ease.InSine);
            _seq.Play();
        }
    }
}