using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using DG.Tweening;
using MoreMountains.Feedbacks;
using Seize.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.Skill
{
    public enum CurrentViewType
    {
        Use,
        Info
    }
    public class SkillView : MonoSeize,IDragHandler,IEndDragHandler, IBeginDragHandler
    {
        [SerializeField] private Image openImage;
        [SerializeField] private TextMeshProUGUI openText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private CurrentViewType viewType;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private ChainView chainPrefab;
        [SerializeField] private MMF_Player shakePlayer;
        
        [SerializeField] private float closedAlpha = 0.5f;
        [SerializeField] private bool isUnChained = false;
        private SkillInstance _skill;
        private bool _isEnable;
        private bool _isDim;
        private ChainView _chainView;

        public override int MaxCount() => 4;

        private const float ChainHitRightInset = 0.25f;
        private Vector3 pivotPos;
        private Vector3 pastOriginPos;
        private const float LerpStrength = 0.2f;
        private const int OpenSortBoost = 10;   // 선택된 유닛의 스킬 UI가 다른 유닛 UI 위에 오도록
        private Canvas _canvas;
        private int _baseSortOrder;

        public override bool CanSeizeNow() =>
            viewType == CurrentViewType.Info && base.CanSeizeNow();

        public override Transform HighlightRoot => openImage.transform;

        public override Rect ChainHitRect(RectTransform toTrm)
        {
            Rect r = toTrm.rect;
            r.xMax -= r.width * ChainHitRightInset;
            return r;
        }
        public void Initialize(Unit.Unit unit ,SkillInstance skill)
        {
            _skill = skill;
            _rectTrm = openImage.GetComponent<RectTransform>();
            _canvas = GetComponent<Canvas>();
            if (_canvas) _baseSortOrder = _canvas.sortingOrder;
            _chainView = Instantiate(chainPrefab, transform.parent);
            _chainView.Initialize(transform.position + new Vector3(2.5f, 0, 0), true);

            transform.SetAsLastSibling();
            _seizable = _skill;
            _targetUnit = unit;
            group.blocksRaycasts = false;
            group.alpha = closedAlpha;
            chainCount = 4;
            pivotPos = transform.position;
            if (isUnChained)
            {
                _chainView.DisableChain();
                group.alpha = 0;
            }
        }

        public void OpenView()
        {
            RewriteTexts();

            openImage.transform.DOLocalMoveX(70, 0.5f).SetEase(Ease.OutExpo);
            _chainView.Open();
            
            _isEnable = true;
            group.blocksRaycasts = true;
            group.DOFade(1f, 0.3f);
            transform.SetAsLastSibling();
            if (_canvas) _canvas.sortingOrder = _baseSortOrder + OpenSortBoost;
        }

        private void RewriteTexts()
        {
            openText.DOFade(1f, 0.3f);
            costText.DOFade(1f, 0.3f);
            openText.SetText(_skill.data.skillName);
            if (_skill.data.skillCooldown <= 0)
            {
                Color colorRGB = Color.white;
                if (_skill.data.Cost < _skill.CurrentCost)
                {
                    colorRGB = new Color(1f,0.5f,0.2f);
                }
                costText.color = colorRGB;
            }
            
            costText.SetText(_skill.CurrentCost.ToString());
            if (_skill.data.skillCooldown > 0)
            {
                SetCool(_skill.OnCooldown());
            } 
        }

        public void CloseView()
        {
            costText.DOFade(0f, 0.35f);
            openText.DOFade(0f, 0.35f);
            openImage.transform.DOLocalMoveX(370, 0.5f).SetEase(Ease.OutExpo);
            _chainView.CloseRight();
            if (isUnChained)
                group.DOFade(0f, 0.3f);

            _isEnable = false;
            group.blocksRaycasts = false;
            if (_canvas) _canvas.sortingOrder = _baseSortOrder;
        }

        public void SetCool(bool isCooldown)
        {
            if (isCooldown)
            {
                openText.color = Color.red;
                costText.color = Color.red;
            }
            else
            {
                openText.color = Color.white;
                costText.color = Color.white;
            }
        }

        public void SetDim(bool dim)
        {
            _isDim = dim;
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            openImage.transform.DOScale(1.025f, 0.2f).SetEase(Ease.OutExpo);
            SelectController.Instance.HoverSkillView(_skill, viewType);
            
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            openImage.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutExpo);
            SelectController.Instance.UnHoverSkillView(viewType);
            
        }
        
        public void SkillClick()
        {
            if (!_isEnable) return;
            if (viewType == CurrentViewType.Use)
            {
                if (!SelectController.Instance.SkillSelect(_skill))
                    SeizeAudio.Instance?.PlaySkillDenied();
            }
            else if (viewType == CurrentViewType.Info)
            {
                SelectSeize();
            }
        }

        public void MoveTargetPos(Vector3 pos)
        {
            _movableTime = Time.time + 0.5f;
            transform.DOMove(pos, 0.5f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                _chainView.Open();
                
                SeizeMainManager.Instance.SeizeMotion = false;
                
            });
            pivotPos = pos;
            _chainView.CloseRight().OnComplete(() =>
            {
                _chainView.Initialize(pos + new Vector3(2.5f, 0, 0), true);
            });
            _chainView.BrokenChain();
        }

        public Vector3 SlotPos => pivotPos;
        public void ShiftTo(Vector3 pos)
        {
            Vector3 delta = pos - pivotPos;
            pivotPos = pos;
            _movableTime = Mathf.Max(_movableTime, Time.time + 0.3f);
            transform.DOMove(pos, 0.3f).SetEase(Ease.OutQuad);
            _chainView.transform.DOMove(_chainView.transform.position + delta, 0.3f).SetEase(Ease.OutQuad);
        }

        public void ChangeViewType() =>
            viewType = viewType == CurrentViewType.Info ? CurrentViewType.Use : CurrentViewType.Info;

        public override void HoverEffect()
        {
            base.HoverEffect();
            if (viewType == CurrentViewType.Use) return;
            if (!CanSeizeNow()) return; 
            _chainView.Shake();

            StartHoverShake(_rectTrm, () =>
                _rectTrm.DOShakeAnchorPos(1f,2f, 30, 90f, false,false).SetLoops(-1, LoopType.Restart));
        }

        public override void UnHoverEffect()
        {
            base.UnHoverEffect();
            if (!StopHoverShake()) return;
            _chainView.StopShake();
        }

        private float _movableTime;

        private void OnDestroy()
        {
            foreach (Component c in GetComponentsInChildren<Component>(true))
                DOTween.Kill(c);
            if (_chainView != null) Destroy(_chainView.gameObject);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!_skill._unit.Data.isMain) return;
            if (Time.time < _movableTime) return;
            Vector3 mousePos = Camera.main!.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;
            Vector3 dir = mousePos - pivotPos;
            
            transform.position = pivotPos + dir.normalized * (dir.magnitude <= LerpStrength ? dir.magnitude : LerpStrength);

            _rectTrm.transform.localPosition = pastOriginPos + new Vector3(Random.Range(-1f,1f),
                Random.Range(-1f,1f),0) * dir.magnitude * 5;
            if (dir.magnitude >= 10)
            {
                shakePlayer.PlayFeedbacks();
                _skill._unit.Data.skillDatas.Remove(_skill.data);
                _skill.Detach(_skill._unit);
                _chainView.BrokenChain();
                Destroy(_chainView.gameObject);
                Destroy(gameObject);
            }
        }


        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_skill._unit.Data.isMain) return;
            _rectTrm.transform.localPosition = pastOriginPos;
            transform.position = pivotPos;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!_skill._unit.Data.isMain) return;
            pastOriginPos = _rectTrm.transform.localPosition;
        }
    }
}
