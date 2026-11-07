using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.SO;
using DG.Tweening;
using Febucci.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _00_WorkFolder.PAP._02_Scripts.Skill
{
    public enum CurrentViewType
    {
        Use,
        Info
    }
    public class SkillView : MonoSeize
    {
        [SerializeField] private Image openImage;
        [SerializeField] private TextMeshProUGUI openText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private CurrentViewType viewType;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private ChainView chainPrefab;
        
        [SerializeField] private float closedAlpha = 0.5f;
        [SerializeField] private float dimAlpha = 0.4f;
        private SkillInstance _skill;
        private bool _isEnable;
        private bool _isDim;
        private ChainView _chainView;

        public override int MaxCount() => 4;

        // 사슬은 오른쪽 25%를 빼고 꽂는다 (이미지가 보이는 프레임 안쪽)
        private const float ChainHitRightInset = 0.25f;

        // 적 스킬(Info)이고 주인공 스킬 칸이 남아 있을 때만. 아군 스킬은 base에서 걸러짐
        // 닫혀 있어도 표시(박동)는 한다. 닫힌 건 raycast가 꺼져 있어 클릭·드롭은 원래 안 됨
        public override bool CanSeizeNow() =>
            viewType == CurrentViewType.Info && base.CanSeizeNow()
            && SeizeMainManager.Instance.mainUnit.SkillInstances.Count < MaxCount();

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
            _chainView = Instantiate(chainPrefab, transform.parent);
            _chainView.Initialize(transform.position + new Vector3(2.5f, 0, 0), true);
            transform.SetAsLastSibling();
            _seizable = _skill;
            _targetUnit = unit;
            group.blocksRaycasts = false;
            group.alpha = closedAlpha;
            chainCount = 4;
        }

        public void OpenView()
        {
            RewriteTexts();

            openImage.transform.DOLocalMoveX(70, 0.5f).SetEase(Ease.OutExpo);
            _chainView.Open();
            
            _isEnable = true;
            group.blocksRaycasts = true;
            FadeGroup();
            transform.SetAsLastSibling();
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
                
            _isEnable = false;
            group.blocksRaycasts = false;
            FadeGroup();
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
            FadeGroup();
        }

        private void FadeGroup()
        {
            float alpha = Mathf.Min(_isEnable ? 1f : closedAlpha, _isDim ? dimAlpha : 1f);
            group.DOKill();
            group.DOFade(alpha, 0.2f);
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
                if (!SelectController.Instance.SkillSelect(_skill)) return;
            }
            else if (viewType == CurrentViewType.Info)
            {
                SelectSeize();
            }
        }

        public void MoveTargetPos(Vector3 pos)
        {
            transform.DOMove(pos, 0.5f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                _chainView.Open();
                
                SeizeMainManager.Instance.SeizeMotion = false;
                
            });
            _chainView.CloseRight().OnComplete(() =>
            {
                _chainView.Initialize(pos + new Vector3(2.5f, 0, 0), true);
            });
            _chainView.BrokenChain();
        }

        public void ChangeViewType() =>
            viewType = viewType == CurrentViewType.Info ? CurrentViewType.Use : CurrentViewType.Info;

        public override void HoverEffect()
        {
            base.HoverEffect();
            if (viewType == CurrentViewType.Use) return;
            if (!CanSeizeNow()) return;   // 아군 스킬·칸이 꽉 찼을 때는 반응 X
            _chainView.Shake();

            StartHoverShake(_rectTrm, () =>
                _rectTrm.DOShakeAnchorPos(1f,2f, 30, 90f, false,false).SetLoops(-1, LoopType.Restart));
        }

        public override void UnHoverEffect()
        {
            base.UnHoverEffect();
            // 흔드는 사이 Use로 바뀌어도 멈추도록 viewType이 아니라 실제로 흔들던 중인지로 판단
            if (!StopHoverShake()) return;
            _chainView.StopShake();
        }
    }
}