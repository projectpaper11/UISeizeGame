using System;
using System.Collections.Generic;
using _00_WorkFolder.KJS._00.Scripts;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class PassiveSelectController : MonoBehaviour
    {
        [SerializeField] CharacterListView characterListView;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private float closeDelay = 0.15f;
        [SerializeField] private float openX = -1000f;
        [SerializeField] private float closedX = -1210f;
        [SerializeField] private float dimAlpha = 0.4f;
        [SerializeField] private float closedAlpha = 0.5f;

        private RectTransform _listArea;
        private Tween _tween;
        private bool _isOpen;
        private bool _isDim;
        private bool _hovering;
        private float _outTime;

        private void Awake()
        {
            _listArea = characterListView.transform as RectTransform;
        }

        public void Initialize(List<PassiveInstance> passives)
        {
            characterListView.SelectionChanged += PassiveDescriptionManager.Instance.DetailPanel.Show;
            characterListView.SetItems(passives, 0);
            characterListView.transform.localPosition = new Vector3(closedX, characterListView.transform.localPosition.y, 0);
            group.blocksRaycasts = false;
            group.alpha = closedAlpha;
        }

        public void Open()
        {
            _tween = characterListView.transform.DOLocalMoveX(openX, 0.2f).SetEase(Ease.OutExpo)
                .OnComplete(() => characterListView.Open());
            
            characterListView.UpdateSelection(0);
            group.blocksRaycasts = true;
            transform.SetAsLastSibling();
            _isOpen = true;
            _hovering = false;
            _outTime = 0f;
            FadeGroup();
        }

        public void Close()
        {
            if (_tween != null)
                _tween.Kill();
            _isOpen = false;
            _hovering = false;
            characterListView.SelectCell(0);
            characterListView.Close();
            characterListView.transform.DOLocalMoveX(closedX, 0.2f).SetEase(Ease.OutExpo);
            PassiveDescriptionManager.Instance.DetailPanel.Close();
            group.blocksRaycasts = false;
            FadeGroup();
        }

        public void SetDim(bool dim)
        {
            _isDim = dim;
            FadeGroup();
        }

        private void FadeGroup()
        {
            float alpha = Mathf.Min(_isOpen ? 1f : closedAlpha, _isDim ? dimAlpha : 1f);
            group.DOKill();
            group.DOFade(alpha, 0.2f);
        }

        private void Update()
        {
            if (!_isOpen) return;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            CharacterDetailPanel panel = PassiveDescriptionManager.Instance.DetailPanel;
            // 상세 패널 영역은 열려 있고 오른쪽에 있을 때만 호버로 인정 (왼쪽이면 스킬 자리라 제외)
            bool inDetail = panel.IsOpen && !panel.IsLeft && Contains((RectTransform)panel.transform, mousePos);
            bool inside = Contains(_listArea, mousePos) || inDetail;

            if (inside)
            {
                _hovering = true;
                _outTime = 0f;
                PassiveInstance data = characterListView.GetCurrentData();
                PassiveDescriptionManager.Instance.DetailPanel.Show(data, transform.position);
                PassiveDescriptionManager.Instance.DetailPanel.Open(transform.position);
                return;
            }
            if (!_hovering) return;

            _outTime += Time.unscaledDeltaTime;
            if (_outTime < closeDelay) return;

            _hovering = false;
            PassiveDescriptionManager.Instance.DetailPanel.Close();
        }
        
        public static bool Contains(RectTransform area, Vector2 screenPos)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screenPos, Camera.main, out Vector2 local))
                return false;
            Rect r = area.rect;
            return r.Contains(local);
        }

        void OnDestroy()
        {
            if (characterListView != null)
            {
                characterListView.SelectionChanged -= PassiveDescriptionManager.Instance.DetailPanel.Show;
            }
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