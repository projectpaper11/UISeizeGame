using System;
using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Seize.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace _00.Scripts.Select
{
    // UI 프레임(Image)과 월드 UnitView(SpriteRenderer) 둘 다에 붙일 수 있다.
    // UnitView에 붙일 때는 BoxCollider2D가 있어야 하고, 카메라에 Physics2DRaycaster가 있어야 마우스를 받는다
    public class FrameSelection : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler , IPointerClickHandler
    {
        private Transform _target;
        private Vector3 _baseScale;
        private Image _image;     // UI 프레임일 때만 있음
        private Shadow _shadow;   // UI 프레임일 때만 있음
        public event Action OnClicked;
        public event Action<LevelUnitDataSO> OnSelected;
        public event Action OnShowDownStarted;   // 프레임이 내려오기 시작할 때
        public event Action OnShownDown;         // 프레임이 다 내려와 걸렸을 때
        public event Action OnHoverEnter;
        public event Action OnHoverExit;

        [Header("내려와 걸리기")]
        [SerializeField] private Transform dropTarget;          // 같이 내려올 묶음. 비우면 부모 (Frames/N)
        [SerializeField] private float dropY = -1000f;          // 내려온 뒤 dropTarget의 로컬 Y
        [SerializeField] private float dropDuration = 0.6f;
        [SerializeField] private float dropOvershoot = 1.2f;   // 클수록 더 많이 지나쳤다가 걸린다
        [SerializeField] private float catchSwing = 3f;        // 걸린 뒤 흔들리는 각도
        [SerializeField] private Transform profileParent;
        [SerializeField] private TextMeshPro nameText;

        private bool _canClick = true;
        private LevelUnitDataSO _data;
        public bool CanClick
        {
            get => _canClick;
            set => _canClick = value;
        }

        public Transform DropTarget =>
            dropTarget != null ? dropTarget : transform.parent != null ? transform.parent : transform;

        private void Awake()
        {
            _target = transform;
            _baseScale = transform.localScale;   // UnitView는 캔버스 밑에서 스케일이 1이 아닐 수 있어서 기준 크기를 기억한다
            TryGetComponent(out _image);
            TryGetComponent(out _shadow);
            if (_shadow != null) _shadow.enabled = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!_canClick)
                return;
            _target.DOScale(_baseScale * 1.08f, 0.2f).SetEase(Ease.OutCubic);
            _target.DOLocalRotate(new Vector3(0f, 0f, 5f), 0.1f);
            if (_image != null) _image.DOFade(1f, 0.1f).SetEase(Ease.OutCubic);
            if (_shadow != null) _shadow.enabled = true;
            SelectDescriptionPanel.Instance.ShowDescription(_data.units[0]);
            OnHoverEnter?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_canClick)
                return;
            _target.DOScale(_baseScale, 0.2f).SetEase(Ease.OutCubic);
            _target.DOLocalRotate(Vector3.zero, 0.1f);
            if (_image != null) _image.DOFade(0.2f, 0.1f).SetEase(Ease.OutCubic);
            if (_shadow != null) _shadow.enabled = false;
            SelectDescriptionPanel.Instance.HideDescription();
            OnHoverExit?.Invoke();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_canClick)
                return;
            OnClicked?.Invoke();
            OnSelected?.Invoke(_data);
            _canClick = false;
        }
    
        public void MakeProfileAndInitialize(LevelUnitDataSO data)
        {
            UnitProfile profile = Instantiate(data.units[0].profile, profileParent);
            _data = data;
            profile.ShadowSprite();
            nameText.SetText(data.units[0].behindName);
        }

        // 사슬에 매달린 채 내려오다 살짝 지나쳤다가(OutBack) 걸리고, 걸린 반동으로 한 번 흔들린다
        // 내려오기 시작해서 사슬이 팽팽히 걸리기까지의 시간.
        // OutBack은 목표를 지나쳤다 돌아오는데, 가장 많이 지나쳐 되돌아서는 순간이 걸리는 순간이다
        // (DOTween OutBack: u=t-1 일 때 u²((s+1)u+s)+1 → 꼭짓점 u = -2s/3(s+1))
        public float CatchTime => dropDuration * (1f - 2f * dropOvershoot / (3f * (dropOvershoot + 1f)));

        public void ShowDownFrame()
        {
            OnShowDownStarted?.Invoke();
            DropTarget.DOLocalMoveY(dropY, dropDuration)
                .SetEase(Ease.OutBack, dropOvershoot)
                .OnComplete(() => OnShownDown?.Invoke());
            DOVirtual.DelayedCall(CatchTime, () =>
            {
                SeizeAudio.Instance?.PlaySelectFrameCatch();
                _target.DOPunchRotation(new Vector3(0f, 0f, catchSwing), 0.8f, 5, 0.6f);
            }).SetLink(gameObject);
        }
    }
}
