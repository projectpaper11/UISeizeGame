using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FancyScrollView;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _00_WorkFolder.KJS._00.Scripts
{
    public class CharacterListCell : FancyCell<PassiveInstance, CharacterListContext>, IMonoSeize, IPointerEnterHandler, IPointerExitHandler, ISeizeHighlightTarget
    {
        [SerializeField] TMP_Text label;
        [SerializeField] Image backgroundImage;
        [SerializeField] private Image selectImage;
        [SerializeField] Button button;
        [SerializeField] ChainView chainPrefab;

        // 닫혔을 때 카드 옆으로 보이는 사진 조각 (PassiveThumb/Portrait)
        [SerializeField] private Image thumbImage;
        

        RectTransform rectTransform;
        CanvasGroup canvasGroup;
        private ChainView _chainView;
        private bool isOpened = false;
        private RectTransform _rectTrm;
        private Tween _shakeTween;
        private PassiveInstance _passive;

        readonly Color normalColor = new Color(0.38f, 0.38f, 0.38f, 1f);
        readonly Color selectedColor = new Color(0.05f, 0.62f, 0.62f, 1f);

        void Awake()
        {
            rectTransform = transform as RectTransform;
            canvasGroup = GetComponent<CanvasGroup>();
            _rectTrm = canvasGroup.transform as RectTransform;
        }

        private void OnDestroy()
        {
            SeizeHighlight.Unregister(this);
            Context.OnOpen -= Open;
            Context.OnClose -= Close;
            _shakeTween?.Kill();
            transform.DOKill();
            selectImage.DOKill();
            // 사슬은 SkillSelectTrm 밑에 따로 만들어져서 패시브 목록이 지워질 때 같이 지운다
            if (_chainView != null) Destroy(_chainView.gameObject);
        }

        public override void Initialize()
        {
            button.onClick.AddListener(() =>
            {
                if (Context.selectedIndex == Index)
                    SelectSeize();
            });
            button.onClick.AddListener(() => Context.onCellClicked?.Invoke(Index));
            Context.OnOpen += Open;
            Context.OnClose += Close;
            _chainView = Instantiate(chainPrefab, SelectController.Instance.SkillSelectTrm);
            _chainView.Initialize(new Vector3(80,40,0), false);
            _chainView.transform.SetAsFirstSibling();
            SeizeHighlight.Register(this);
        }

        public Transform HighlightRoot => _rectTrm;

        // 보이는 칸의 적 패시브만 (아군 패시브는 CanSeizePassive에서 걸러짐)
        public bool CanSeizeNow() =>
            _passive != null && gameObject.activeInHierarchy && SeizeMainManager.Instance.CanSeizePassive(_passive);

        public override void UpdateContent(PassiveInstance itemData)
        {
            label.text = itemData.data.PassiveName;

            bool selected = Context.selectedIndex == Index;
            backgroundImage.color = selected ? selectedColor : normalColor;
            selectImage.DOFade(selected ? 1f : 0f, 0.2f);
            rectTransform.localScale = selected ? Vector3.one * 1.05f : Vector3.one;

            _passive = itemData;

            Sprite portrait = itemData.data.Portrait;
            thumbImage.sprite = portrait;
            thumbImage.enabled = portrait != null;
        }

        public override void SetVisible(bool visible)
        {
            base.SetVisible(visible);
            
            _chainView.Group.alpha = visible ? 1f : 0f;
        }

        public override void UpdatePosition(float position)
        {
            RectTransform container = rectTransform.parent as RectTransform;

            UnHoverEffect();
            
            float y = (0.5f - position) * container.rect.height;

            rectTransform.anchoredPosition = new Vector2(0f, y);

            if (isOpened)
            {
                _chainView.transform.position = transform.position + new Vector3(-1.3f, 0, 0);
            }
        }

        private void Open()
        {
            isOpened = true;
            _chainView.transform.position = transform.position + new Vector3(-1.3f, 0, 0);
            _chainView.Open();
        }

        private void Close()
        {
            isOpened = false;
            _chainView.CloseLeft();
        }


        public int MaxCount() => 0;

        public void SelectSeize()
        {
            if (SeizeMainManager.Instance.CurrentEnable && SeizeMainManager.Instance.CanSeizePassive(_passive))
            {
                SeizeMainManager.Instance.FireChainEffect(_rectTrm, 3, _passive, _passive._unit, this).Forget();
            }

        }

        private void Hover()
        {
            if (!SeizeMainManager.Instance.CurrentEnable || !SeizeMainManager.Instance.CanSeizePassive(_passive)) return;
            HoverEffect();
        }

        private void UnHover()
        {
            if (!SeizeMainManager.Instance.CurrentEnable || !SeizeMainManager.Instance.CanSeizePassive(_passive)) return;
            UnHoverEffect();
        }

        public void HoverEffect()
        {
            SeizeMainManager.Instance.SetLastSeize(this);
            _chainView.Shake();

            if (_shakeTween != null && _shakeTween.IsActive()) return;
            _shakeTween = _rectTrm.DOShakeAnchorPos(1f,2f, 30, 90f, false,false).SetLoops(-1, LoopType.Restart);
        }

        public void UnHoverEffect()
        {
            SeizeMainManager.Instance.SetLastSeize(this);

            _chainView.StopShake();
            
            if (_shakeTween != null)
                _shakeTween.Kill();
        }

        public void Pull(Unit target, Unit sender)
        {
            PassiveDescriptionManager.Instance.DetailPanel.Close();
            PassiveDescriptionManager.Instance.DetailPanel.IsEnable = false;
            _chainView.BrokenChain();
            _chainView.CloseLeft();
            Transform originParent = transform.parent;
            transform.SetParent(SelectController.Instance.SkillSelectTrm);
            
            SequenceManager.Instance.UnitViews[target].UnitUI.PassiveViewController.SetIndex(target.PassiveInstances.Count-2);
            
            transform.DOMove(SequenceManager.Instance.UnitViews[target].transform.position 
                             + new Vector3(2.75f,0.5f,0),
                0.4f)
                .SetEase(Ease.OutBack)
                .OnComplete(() =>
            {
                PassiveDescriptionManager.Instance.DetailPanel.IsEnable = true;
                SeizeMainManager.Instance.SeizeMotion = false;
                SequenceManager.Instance.UnitViews[target].UnitUI.RefreshPassive(target.PassiveInstances, target.PassiveInstances.Count-2);
                transform.SetParent(originParent);
                SequenceManager.Instance.UnitViews[sender].UnitUI.RefreshPassive(sender.PassiveInstances);
                _chainView.Open();
            });
        }

        public void Connect(Unit target, Unit sender)
        {
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Hover();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            UnHover();
        }
    }
}