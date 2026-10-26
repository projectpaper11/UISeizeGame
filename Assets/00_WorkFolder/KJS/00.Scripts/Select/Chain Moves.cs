using System;
using System.Collections.Generic;
using _00.Scripts.Select;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ChainMoves : MonoBehaviour
{
    [SerializeField]private FrameSelection frameSelection;
    [SerializeField] private RectTransform parentTrs;
    [SerializeField]private RectTransform[] _chains;
    [SerializeField]private RectTransform _bringDestination;

    [Header("시작: 사슬이 계속 흘러내림")]
    [SerializeField] private float fastFlowSpeed = 600f;      // 프레임이 내려오기 전 속도 (1초에 내려가는 거리)
    [SerializeField] private float slowFlowSpeed = 60f;       // 프레임이 내려온 뒤 속도
    [SerializeField] private float slowDownDuration = 0.6f;   // 빠른 속도에서 느린 속도로 줄어드는 시간

    [Header("선택: 사슬 3개가 뻗어 와 박힘")]
    [SerializeField] private int linkCount = 3;
    [SerializeField] private float linkOriginDistance = 1500f; // 사슬이 시작되는 거리 (화면 밖)
    [SerializeField] private float linkExtendDuration = 0.1f;  // 사슬 하나가 뻗어 오는 시간
    [SerializeField] private Vector2 linkInterval = new Vector2(0.05f, 0.14f);
    [SerializeField] private float linkAttachArea = 0.6f;      // 프레임 안에서 박히는 범위 (프레임 크기 대비)
    [SerializeField] private float linkImpact = 15f;           // 박힐 때 프레임이 밀리는 거리
    [SerializeField] private float spinWait = 0.3f;            // FrameSelection 클릭 회전이 끝날 때까지

    [Header("선택: 사슬이 끊기고 나머지가 사라짐")]
    [SerializeField] private MMF_Player chainBreakEffect;      // PAP/04_Prefabs/Effects/BrokenChain
    [SerializeField] private float breakDelay = 0.25f;         // 다 박힌 뒤 끊기기 전 대기
    [SerializeField] private float breakStagger = 0.12f;       // 칸마다 끊기는 시점을 조금씩 어긋나게
    [SerializeField] private float chainFadeDuration = 0.2f;
    [SerializeField] private float vanishDuration = 0.45f;     // 선택 안 된 프레임이 떨어지며 사라지는 시간
    [SerializeField] private float vanishFallDistance = 250f;
    [SerializeField] private float vanishAngle = 30f;

    // 선택된 칸이 생기면 모든 칸에 알린다
    private static event Action<ChainMoves> AnySelected;

    // 선택될 때 뻗어 오는 사슬 하나
    private class Link
    {
        public RectTransform Rect;
        public Vector2 Origin;       // 시작점 (프레임들 뒤 컨테이너 기준, 고정)
        public Vector2 AttachLocal;  // 프레임 안에 박히는 지점 (프레임 기준)
        public float Progress;       // 0 → 1 로 뻗어 나감
    }

    private readonly List<Tween> _flows = new List<Tween>();
    private readonly List<(RectTransform chain, float worldY)> _pinnedChains = new List<(RectTransform, float)>();
    private readonly List<Link> _links = new List<Link>();
    private bool _frameLanded;
    private RectTransform _frame;
    private RectTransform _linkContainer;

    private void Start()
    {
        _frame = (RectTransform)frameSelection.transform;
        _linkContainer = (RectTransform)parentTrs.parent;   // Frames: 프레임 묶음들의 부모

        frameSelection.OnClicked += MoveChains;
        frameSelection.OnShownDown += SlowDown;
        AnySelected += OnAnySelected;

        foreach (RectTransform chain in _chains)
            StartFlow(chain);

        // 처음부터 화면을 가로지르는 긴 사슬(Frames/N 안의 Chain 1_3 등)도 같이 흘러내리게 한다
        foreach (Transform child in parentTrs)
        {
            if (child == frameSelection.transform) continue;
            if (!child.TryGetComponent(out Image _)) continue;
            StartFlow((RectTransform)child);
            _pinnedChains.Add(((RectTransform)child, child.position.y));
        }
    }

    private void LateUpdate()
    {
        if (!_frameLanded) PinChains();

        // 프레임이 흔들려도 사슬 끝이 박힌 지점을 계속 따라간다
        foreach (Link link in _links)
            UpdateLink(link);
    }

    // 긴 사슬은 프레임 묶음의 자식이라, 프레임이 내려올 때 같이 끌려 내려가서 갑자기 빨라 보였다.
    // 프레임이 다 내려올 때까지는 화면 위치를 그대로 붙잡아 두고, 흘러내림 속도만 보이게 한다
    private void PinChains()
    {
        foreach ((RectTransform chain, float worldY) in _pinnedChains)
        {
            if (chain == null) continue;
            Vector3 p = chain.position;
            p.y = worldY;
            chain.position = p;
        }
    }

    // 사슬은 타일 이미지라 아래쪽부터 고리가 깔린다.
    // 윗부분(피벗)은 그대로 두고 높이를 고리 한 칸만큼 늘렸다 되돌리기를 반복하면 고리가 끊김 없이 계속 내려가 보인다
    // 기본 길이는 느린 속도 기준이고, 처음엔 timeScale을 올려서 빠르게 돌린다
    private void StartFlow(RectTransform chain)
    {
        Image image = chain.GetComponent<Image>();
        if (image == null || image.sprite == null || slowFlowSpeed <= 0f) return;

        float tile = image.sprite.rect.height / image.pixelsPerUnit;
        float baseHeight = chain.sizeDelta.y;
        Tween flow = DOTween.To(() => chain.sizeDelta.y, h => chain.sizeDelta = new Vector2(chain.sizeDelta.x, h),
                baseHeight + tile, tile / slowFlowSpeed)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .SetLink(chain.gameObject);
        flow.timeScale = fastFlowSpeed / slowFlowSpeed;
        _flows.Add(flow);
    }

    // 프레임이 다 내려오면 사슬이 서서히 느려져서 천천히만 내려간다
    private void SlowDown()
    {
        _frameLanded = true;

        foreach (Tween flow in _flows)
        {
            if (flow == null || !flow.IsActive()) continue;
            DOTween.To(() => flow.timeScale, s => flow.timeScale = s, 1f, slowDownDuration)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject);
        }
    }

    private void MoveChains()
    {
        bool _first = true;
        Sequence seq = DOTween.Sequence().SetLink(gameObject);
        seq.AppendInterval(spinWait);

        // 랜덤한 방향에서 랜덤한 간격으로 사슬이 촤차착 뻗어 와 박힌다
        for (int i = 0; i < linkCount; i++)
        {
            seq.AppendCallback(FireLink);
            seq.AppendInterval(Random.Range(linkInterval.x, linkInterval.y));
            if (_first)
            {
                if (FadeManager.Instance != null)
                    FadeManager.Instance.FadeInMoveNextScene(null);
                _first = false;
            }
                
        }

        // 다 박히면 모든 칸의 사슬이 끊기고, 선택된 프레임만 남는다
        seq.AppendInterval(breakDelay);
        seq.AppendCallback(() =>
        {
            AnySelected?.Invoke(this);
        });
    }

    private void OnAnySelected(ChainMoves selected)
    {
        bool isSelected = selected == this;

        DOVirtual.DelayedCall(
            isSelected ? 0f : Random.Range(0f, breakStagger),
            () => BreakChains(isSelected)
        ).SetLink(gameObject);
    }

    // 걸려 있던 사슬을 끊는다. 선택 안 된 칸은 프레임까지 떨어지며 사라진다
    private void BreakChains(bool isSelected)
    {
        _frameLanded = true;

        if (chainBreakEffect != null)
        {
            Vector3 breakPoint = _frame.TransformPoint(
                new Vector3(0f, _frame.rect.yMax, 0f)
            );

            MMF_Player effect = Instantiate(
                chainBreakEffect,
                breakPoint,
                Quaternion.identity
            );

            effect.PlayFeedbacks();
        }

        Sequence seq = DOTween.Sequence().SetLink(gameObject);

        foreach ((RectTransform chain, float _) in _pinnedChains)
            AddFadeToSequence(seq, chain);

        foreach (RectTransform chain in _chains)
            AddFadeToSequence(seq, chain);

        if (!isSelected)
        {
            Vanish();
        }
        else
        {
            // 모든 사슬 페이드가 완료된 후 씬 전환
            seq.OnComplete(() =>
            {
                
            });
        }
    }

    private void AddFadeToSequence(Sequence seq, RectTransform chain)
    {
        if (chain == null || !chain.TryGetComponent(out Image image))
            return;

        seq.Join(image.DOFade(0f, chainFadeDuration)
            .SetLink(chain.gameObject)
            .OnComplete(() => chain.gameObject.SetActive(false)));
    }

    private void FadeOutAndHide(RectTransform chain)
    {
        if (chain == null || !chain.TryGetComponent(out Image image)) return;
        image.DOFade(0f, chainFadeDuration).SetLink(chain.gameObject)
            .OnComplete(() => chain.gameObject.SetActive(false));
    }

    // 선택 안 된 프레임: 툭 흔들리고, 기울며 떨어지면서 사라진다
    private void Vanish()
    {
        Sequence seq = DOTween.Sequence().SetLink(parentTrs.gameObject);
        seq.Append(_frame.DOShakeAnchorPos(0.15f, 10f, 20));
        seq.Append(_frame.DOAnchorPosY(_frame.anchoredPosition.y - vanishFallDistance, vanishDuration).SetEase(Ease.InQuad));
        seq.Join(_frame.DORotate(new Vector3(0f, 0f, Random.Range(-vanishAngle, vanishAngle)), vanishDuration).SetEase(Ease.InQuad));
        foreach (Image image in _frame.GetComponentsInChildren<Image>())
            seq.Join(image.DOFade(0f, vanishDuration).SetEase(Ease.InQuad));
        seq.OnComplete(() => parentTrs.gameObject.SetActive(false));
    }

    private void FireLink()
    {
        // 원래 사슬 이미지를 복제해서 프레임들보다 뒤에 둔다. 사슬 끝이 프레임에 가려진다
        RectTransform rect = Instantiate(_chains[0], _linkContainer);
        rect.SetAsFirstSibling();
        Image image = rect.GetComponent<Image>();
        image.raycastTarget = false;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0f);   // 시작점 쪽을 고정하고 프레임 쪽으로 늘어난다
        rect.localScale = Vector3.one;
        rect.sizeDelta = new Vector2(image.sprite.rect.width / image.pixelsPerUnit, 0f);

        Vector2 half = _frame.rect.size * (linkAttachArea * 0.5f);
        Link link = new Link
        {
            Rect = rect,
            AttachLocal = new Vector2(Random.Range(-half.x, half.x), Random.Range(-half.y, half.y))
        };
        Vector2 attach = AttachPoint(link);
        float angle = Random.Range(0f, Mathf.PI * 2f);
        link.Origin = attach + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * linkOriginDistance;
        _links.Add(link);
        UpdateLink(link);

        Vector2 pushDir = (attach - link.Origin).normalized;
        DOTween.To(() => link.Progress, p => link.Progress = p, 1f, linkExtendDuration)
            .SetEase(Ease.OutQuad)
            .SetLink(rect.gameObject)
            .OnComplete(() => _frame.DOPunchAnchorPos(pushDir * linkImpact, 0.15f, 10).SetLink(_frame.gameObject));
    }

    private Vector2 AttachPoint(Link link) =>
        _linkContainer.InverseTransformPoint(_frame.TransformPoint(link.AttachLocal));

    private void UpdateLink(Link link)
    {
        if (link.Rect == null) return;
        Vector2 attach = AttachPoint(link);
        Vector2 dir = attach - link.Origin;

        link.Rect.anchoredPosition = link.Origin;
        link.Rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
        link.Rect.sizeDelta = new Vector2(link.Rect.sizeDelta.x, dir.magnitude * link.Progress);
    }

    private void OnDisable()
    {
        frameSelection.OnClicked -= MoveChains;
        frameSelection.OnShownDown -= SlowDown;
        AnySelected -= OnAnySelected;
    }
}
