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

        private const int OpenSortBoost = 10;   // 선택된 유닛의 패시브 UI가 다른 유닛 UI 위에 오도록

        private RectTransform _listArea;
        private Canvas _canvas;
        private int _baseSortOrder;
        private Tween _tween;
        private bool _isOpen;
        private bool _isDim;
        private bool _hovering;
        private float _outTime;
        // 상세 패널은 하나를 같이 쓰므로, 지금 패널을 띄운 컨트롤러만 패널 영역/닫기를 다룬다
        private static PassiveSelectController _detailOwner;

        private void Awake()
        {
            _listArea = characterListView.transform as RectTransform;
            _canvas = GetComponent<Canvas>();
            if (_canvas) _baseSortOrder = _canvas.sortingOrder;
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
            if (_canvas) _canvas.sortingOrder = _baseSortOrder + OpenSortBoost;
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
            if (_detailOwner == this || _detailOwner == null)
            {
                PassiveDescriptionManager.Instance.DetailPanel.Close();
                _detailOwner = null;
            }
            group.blocksRaycasts = false;
            if (_canvas) _canvas.sortingOrder = _baseSortOrder;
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
            bool inDetail = _detailOwner == this && panel.IsOpen && Contains((RectTransform)panel.transform, mousePos);
            bool inside = Contains(_listArea, mousePos) || inDetail;

            if (inside)
            {
                _detailOwner = this;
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
            if (_detailOwner != this) return;
            _detailOwner = null;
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
            if (_detailOwner == this) _detailOwner = null;
            _tween?.Kill();
            group.DOKill();
            if (characterListView != null)
            {
                characterListView.transform.DOKill();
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