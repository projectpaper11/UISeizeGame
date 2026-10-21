using System.Collections.Generic;
using _00_WorkFolder.KJS._00.Scripts;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class PassiveSelectController : MonoBehaviour, IPointerExitHandler
    {
        [SerializeField] CharacterListView characterListView;
        [SerializeField] CharacterDetailPanel detailPanel;
        [SerializeField] private CanvasGroup group;

        private Tween _tween;
        public void Initialize(List<PassiveInstance> passives)
        {
            characterListView.SelectionChanged += detailPanel.Show;
            characterListView.SetItems(passives, 0);
            characterListView.transform.localPosition = new Vector3(-1210, characterListView.transform.localPosition.y, 0);
        }

        public void Open()
        {
            _tween = characterListView.transform.DOLocalMoveX(-940, 0.2f).SetEase(Ease.OutExpo)
                .OnComplete(() => characterListView.Open());
            
            characterListView.UpdateSelection(0);
            group.blocksRaycasts = true;
        }

        public void Close()
        {
            if (_tween != null)
                _tween.Kill();
            characterListView.SelectCell(0);
            characterListView.Close();
            characterListView.transform.DOLocalMoveX(-1210, 0.2f).SetEase(Ease.OutExpo);
            detailPanel.Close();
            group.blocksRaycasts = false;
        }

        void OnDestroy()
        {
            if (characterListView != null)
            {
                characterListView.SelectionChanged -= detailPanel.Show;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            detailPanel.Close();
        }

        public void Refresh(List<PassiveInstance> passives, int index)
        {
            characterListView.SetItems(passives, index);
        }

        public void SetIndex(int index)
        {
            characterListView.SelectCell(index);
        }
    }
}