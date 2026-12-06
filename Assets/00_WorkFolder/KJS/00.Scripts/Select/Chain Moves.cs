using System;
using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00.Scripts.Select;
using DG.Tweening;
using MoreMountains.Feedbacks;
using Seize.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ChainMoves : MonoBehaviour
{
    [SerializeField]private FrameSelection frameSelection;
    [SerializeField] private RectTransform parentTrs;
    [SerializeField]private RectTransform[] _chains;
    [SerializeField]private RectTransform _bringDestination;

    [Header("시작: 프레임이 내려오기 전까지 사슬이 흘러내림")]
    [SerializeField] private float fastFlowSpeed = 600f;      // 흘러내리는 속도 (1초에 내려가는 거리)
    [SerializeField] private float flowStopDuration = 0.15f;  // 프레임이 내려오기 시작하면 이 시간 안에 멈춘다

    [Header("마우스 올림: 사슬 흔들림")]
    [SerializeField] private float hoverRattle = 4f;          // 사슬이 좌우로 덜컹이는 정도
    [SerializeField] private float hoverLift = 8f;            // 사슬이 당겨지듯 프레임이 들리는 정도

    [Header("선택: 사슬 3개가 뻗어 와 박힘")]
    [SerializeField] private int linkCount = 3;
    [SerializeField] private float linkOriginDistance = 1500f; // 사슬이 시작되는 거리 (화면 밖)
    [SerializeField] private float linkExtendDuration = 0.1f;  // 사슬 하나가 뻗어 오는 시간
    [SerializeField] private Vector2 linkInterval = new Vector2(0.05f, 0.14f);
    [SerializeField] private float linkBaseAngle = 90f;        // 첫 방향 (90 = 위). 나머지는 같은 간격으로 나눈다 (3개면 위·왼쪽 아래·오른쪽 아래)
    [SerializeField] private float linkAngleJitter = 15f;      // 방향마다 살짝 흔드는 각도 (±)
    [SerializeField] private float linkOffscreenMargin = 300f; // 사슬 시작점을 화면 끝에서 이만큼 더 바깥에 둔다
    [SerializeField] private float linkAttachJitter = 0.2f;    // 박히는 위치를 살짝 흔드는 범위 (프레임 크기 대비)
    [SerializeField] private float linkImpact = 15f;           // 박힐 때 프레임이 밀리는 거리

    [Header("선택: 박힐 때마다 피드백")]
    [SerializeField] private float impactTwist = 7f;           // 박힌 위치 쪽으로 비틀리는 각도
    [SerializeField] private float impactSquash = 0.07f;       // 순간 찌그러지는 정도 (크기 대비)
    [SerializeField] private float impactRattle = 7f;          // 매달린 사슬이 덜컹이는 정도
    [SerializeField] private float neighborRattle = 3f;        // 옆 칸 사슬도 같이 울리는 정도
    [SerializeField] private float neighborTwist = 1.5f;       // 옆 칸 프레임이 흔들리는 각도
    [SerializeField] private float cameraShake = 0.08f;        // 화면 흔들림 (월드 단위, 0이면 끔)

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
    // 어느 칸에든 사슬이 박히면 모든 칸에 알린다 (옆 칸도 같이 울리게)
    private static event Action<ChainMoves> AnyImpact;
    private static Tween _cameraShake;

    // 선택될 때 뻗어 오는 사슬 하나
    private class Link
    {
        public RectTransform Rect;
        public Vector2 Origin;       // 시작점 (프레임들 뒤 컨테이너 기준, 고정)
        public Vector2 AttachLocal;  // 프레임 안에 박히는 지점 (프레임 기준)
        public float Progress;       // 0 → 1 로 뻗어 나감
    }

    private readonly List<Tween> _flows = new List<Tween>();
    private readonly List<RectTransform> _hangingChains = new List<RectTransform>();   // 프레임이 매달린 긴 사슬
    private readonly List<Link> _links = new List<Link>();
    private bool _landed;
    private int _impacts;       // 선택 후 박힌 사슬 수. 첫 사슬만 '촤르르', 나머지는 '칭'
    private Transform _frame;   // UI 프레임(RectTransform) 또는 월드 UnitView
    private RectTransform _linkContainer;
    private Vector3 _frameBaseScale;
    private Tween _punchPos, _punchRot, _punchScale;

    private void Start()
    {
        _frame = frameSelection.transform;
        _frameBaseScale = _frame.localScale;
        _linkContainer = (RectTransform)parentTrs.parent;   // Frames: 프레임 묶음들의 부모

        frameSelection.OnClicked += MoveChains;
        frameSelection.OnShowDownStarted += StopFlow;
        frameSelection.OnShownDown += OnLanded;
        frameSelection.OnHoverEnter += OnHoverEnter;
        frameSelection.OnHoverExit += OnHoverExit;
        AnySelected += OnAnySelected;
        AnyImpact += OnAnyImpact;

        foreach (RectTransform chain in _chains)
            StartFlow(chain);

        // 처음부터 화면을 가로지르는 긴 사슬(Frames/N 안의 Chain 1_3 등)도 같이 흘러내리게 한다
        foreach (Transform child in parentTrs)
        {
            if (child == frameSelection.transform) continue;
            if (!child.TryGetComponent(out Image _)) continue;
            StartFlow((RectTransform)child);
            _hangingChains.Add((RectTransform)child);
        }
    }

    private void LateUpdate()
    {
        // 프레임이 흔들려도 사슬 끝이 박힌 지점을 계속 따라간다
        foreach (Link link in _links)
            UpdateLink(link);
    }

    // 사슬은 타일 이미지라 아래쪽부터 고리가 깔린다.
    // 윗부분(피벗)은 그대로 두고 높이를 고리 한 칸만큼 늘렸다 되돌리기를 반복하면 고리가 끊김 없이 계속 내려가 보인다
    private void StartFlow(RectTransform chain)
    {
        Image image = chain.GetComponent<Image>();
        if (image == null || image.sprite == null || fastFlowSpeed <= 0f) return;

        float tile = image.sprite.rect.height / image.pixelsPerUnit;
        float baseHeight = chain.sizeDelta.y;
        Tween flow = DOTween.To(() => chain.sizeDelta.y, h => chain.sizeDelta = new Vector2(chain.sizeDelta.x, h),
                baseHeight + tile, tile / fastFlowSpeed)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .SetLink(chain.gameObject);
        _flows.Add(flow);
    }

    // 프레임이 내려오기 시작하면 사슬은 흘러내림을 멈추고, 프레임을 매단 채 같이 내려가 걸린다
    private void StopFlow()
    {
        foreach (Tween flow in _flows)
        {
            if (flow == null || !flow.IsActive()) continue;
            DOTween.To(() => flow.timeScale, s => flow.timeScale = s, 0f, flowStopDuration)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject)
                .OnComplete(() => flow.Kill());
        }
    }

    private void OnLanded() => _landed = true;

    // 마우스를 올리면 매달린 사슬이 덜컹이고, 당겨지듯 프레임이 살짝 들렸다 내려온다
    private void OnHoverEnter()
    {
        if (!_landed) return;
        SeizeAudio.Instance?.PlaySelectHover();
        RattleChains(hoverRattle);
        Transform lift = frameSelection.DropTarget;   // 프레임과 같이 매달린 묶음
        lift.DOComplete();
        lift.DOPunchPosition(_linkContainer.TransformVector(Vector3.up * hoverLift), 0.35f, 6).SetLink(lift.gameObject);
    }

    private void OnHoverExit()
    {
        if (!_landed) return;
        RattleChains(hoverRattle * 0.5f);
    }

    private void RattleChains(float strength)
    {
        foreach (RectTransform chain in _hangingChains)
        {
            if (chain == null || !chain.gameObject.activeInHierarchy) continue;
            chain.DOComplete();
            chain.DOShakeAnchorPos(0.4f, new Vector2(strength, 0f), 18, 0f, false, true).SetLink(chain.gameObject);
        }
    }

    private void MoveChains()
    {
        bool _first = true;
        // 고른 칸을 맨 앞으로. 박히는 사슬은 그 바로 뒤에 넣어서 다른 프레임들보다는 앞에 그려진다
        parentTrs.SetAsLastSibling();

        // 클릭하자마자 첫 사슬이 바로 박힌다
        Sequence seq = DOTween.Sequence().SetLink(gameObject);

        // 정해진 방향들에서 순서만 섞어서, 랜덤한 간격으로 촤차착 뻗어 와 박힌다
        List<int> order = new List<int>();
        for (int i = 0; i < linkCount; i++) order.Add(i);
        for (int i = order.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (order[i], order[j]) = (order[j], order[i]);
        }

        for (int i = 0; i < linkCount; i++)
        {
            int dir = order[i];
            seq.AppendCallback(() => FireLink(dir));
            seq.AppendInterval(Random.Range(linkInterval.x, linkInterval.y));
            if (_first)
            {
                seq.AppendCallback(() =>
                {
                    if (FadeManager.Instance != null)
                        FadeManager.Instance.FadeInMoveNextScene((int)SceneIndex.Battle);
                });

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
        SeizeAudio.Instance?.StopSelectFlow();   // 위험 스테이지에서 계속 흐르던 끌림 소리도 여기서 끊긴다
        // 사슬이 유리처럼 '쨍그랑' 깨진다. 고른 칸은 크게, 나머지는 작게
        if (isSelected) SeizeAudio.Instance?.PlaySelectBreakStrike();
        else SeizeAudio.Instance?.PlaySelectBreak();
        if (chainBreakEffect != null)
        {
            Vector3 breakPoint = FrameTopWorld();

            MMF_Player effect = Instantiate(
                chainBreakEffect,
                breakPoint,
                Quaternion.identity
            );

            effect.PlayFeedbacks();
        }

        Sequence seq = DOTween.Sequence().SetLink(gameObject);

        foreach (RectTransform chain in _hangingChains)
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
        Sequence seq = DOTween.Sequence().SetLink(gameObject);
        seq.Append(_frame.DOShakePosition(0.15f, CanvasToWorld(10f), 20));
        seq.AppendCallback(() => SeizeAudio.Instance?.PlaySelectFrameFall());
        seq.Append(_frame.DOMoveY(_frame.position.y - CanvasToWorld(vanishFallDistance), vanishDuration).SetEase(Ease.InQuad));
        seq.Join(_frame.DOLocalRotate(new Vector3(0f, 0f, Random.Range(-vanishAngle, vanishAngle)), vanishDuration).SetEase(Ease.InQuad));

        // UI 프레임(Image·UI 글자)과 UnitView(스프라이트·월드 글자) 모두 투명하게
        foreach (Graphic graphic in _frame.GetComponentsInChildren<Graphic>())
            seq.Join(graphic.DOFade(0f, vanishDuration).SetEase(Ease.InQuad));
        foreach (SpriteRenderer sprite in _frame.GetComponentsInChildren<SpriteRenderer>())
            seq.Join(sprite.DOFade(0f, vanishDuration).SetEase(Ease.InQuad));
        foreach (TextMeshPro text in _frame.GetComponentsInChildren<TextMeshPro>())
        {
            TextMeshPro t = text;
            seq.Join(DOTween.To(() => t.alpha, a => t.alpha = a, 0f, vanishDuration).SetEase(Ease.InQuad));
        }

        seq.OnComplete(() =>
        {
            parentTrs.gameObject.SetActive(false);
            _frame.gameObject.SetActive(false);   // UnitView처럼 묶음 밖에 있어도 같이 숨긴다
        });
    }

    // 캔버스 단위 거리를 월드 거리로 (UnitView는 월드 좌표로 움직이므로)
    private float CanvasToWorld(float canvasUnits) =>
        _linkContainer.TransformVector(Vector3.up * canvasUnits).magnitude;

    // 프레임 크기 (프레임 기준 로컬 단위). UI면 RectTransform, UnitView면 스프라이트 범위로 잰다
    private Vector2 FrameSize()
    {
        if (_frame is RectTransform rt) return rt.rect.size;
        if (!TryGetSpriteBounds(out Bounds b)) return Vector2.one;
        Vector3 scale = _frame.lossyScale;
        return new Vector2(b.size.x / Mathf.Abs(scale.x), b.size.y / Mathf.Abs(scale.y));
    }

    // 프레임 윗부분 가운데 (사슬이 걸린 곳)
    private Vector3 FrameTopWorld()
    {
        if (_frame is RectTransform rt) return rt.TransformPoint(new Vector3(0f, rt.rect.yMax, 0f));
        if (!TryGetSpriteBounds(out Bounds b)) return _frame.position;
        return new Vector3(_frame.position.x, b.max.y, _frame.position.z);
    }

    private bool TryGetSpriteBounds(out Bounds bounds)
    {
        bounds = default;
        bool found = false;
        foreach (SpriteRenderer sprite in _frame.GetComponentsInChildren<SpriteRenderer>())
        {
            if (sprite.sprite == null || !sprite.enabled) continue;
            if (!found) { bounds = sprite.bounds; found = true; }
            else bounds.Encapsulate(sprite.bounds);
        }
        return found;
    }

    private void FireLink(int dirIndex)
    {
        // 원래 사슬 이미지를 복제해서 프레임들보다 뒤에 둔다. 사슬 끝이 프레임에 가려진다
        RectTransform rect = Instantiate(_chains[0], _linkContainer);
        rect.SetSiblingIndex(parentTrs.GetSiblingIndex());   // 고른 칸 바로 뒤 (다른 프레임들보다는 앞)
        Image image = rect.GetComponent<Image>();
        image.raycastTarget = false;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0f);   // 시작점 쪽을 고정하고 프레임 쪽으로 늘어난다
        rect.localScale = Vector3.one;
        rect.sizeDelta = new Vector2(image.sprite.rect.width / image.pixelsPerUnit, 0f);

        Vector2 half = FrameSize() * (linkAttachJitter * 0.5f);
        Link link = new Link
        {
            Rect = rect,
            AttachLocal = new Vector2(Random.Range(-half.x, half.x), Random.Range(-half.y, half.y))
        };
        Vector2 attach = AttachPoint(link);
        float angle = (LinkAngle(dirIndex) + Random.Range(-linkAngleJitter, linkAngleJitter)) * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        // 기본 거리와 "화면 끝 + 여유" 중 먼 쪽에서 시작해서, 시작점이 절대 화면에 보이지 않게
        float distance = Mathf.Max(linkOriginDistance, DistanceToScreenEdge(attach, dir) + linkOffscreenMargin);
        link.Origin = attach + dir * distance;
        _links.Add(link);
        UpdateLink(link);

        Vector2 pushDir = (attach - link.Origin).normalized;
        DOTween.To(() => link.Progress, p => link.Progress = p, 1f, linkExtendDuration)
            .SetEase(Ease.OutQuad)
            .SetLink(rect.gameObject)
            .OnComplete(() => Impact(pushDir, link.AttachLocal));
    }

    // 사슬이 박힌 순간: 프레임이 밀리며 박힌 쪽으로 비틀리고 찌그러진다.
    // 매달린 사슬이 덜컹이고, 옆 칸도 같이 울리고, 화면이 짧게 흔들린다
    private void Impact(Vector2 pushDir, Vector2 attachLocal)
    {
        // 전투에서 사슬이 걸릴 때와 같은 소리로, 첫 사슬 '촤르르 칭칭칭' 뒤로 '칭' '칭'이 이어져 촤차착 박힌다
        if (_impacts++ == 0) SeizeAudio.Instance?.PlaySelectStrike();   // 고른 순간 첫 사슬은 '촹', 나머지는 '창창'
        else SeizeAudio.Instance?.PlaySeizeTing();
        // 겹치는 펀치끼리 위치가 밀리지 않게 이전 것은 끝까지 마무리하고 새로 건다
        _punchPos?.Complete();
        _punchRot?.Complete();
        _punchScale?.Complete();

        _punchPos = _frame.DOPunchPosition(_linkContainer.TransformVector(pushDir * linkImpact), 0.2f, 12, 0.6f)
            .SetLink(_frame.gameObject);

        // 가운데보다 어느 쪽에 박혔는지에 따라 도는 방향이 달라진다 (박힌 위치 × 미는 방향)
        float side = Mathf.Sign(attachLocal.x * pushDir.y - attachLocal.y * pushDir.x);
        if (side == 0f) side = Random.value < 0.5f ? -1f : 1f;
        _punchRot = _frame.DOPunchRotation(new Vector3(0f, 0f, side * impactTwist), 0.3f, 10, 0.5f)
            .SetLink(_frame.gameObject);

        _punchScale = _frame.DOPunchScale(_frameBaseScale * impactSquash, 0.15f, 8, 1f)
            .SetLink(_frame.gameObject);

        RattleChains(impactRattle);
        AnyImpact?.Invoke(this);

        Camera cam = Camera.main;
        if (cameraShake > 0f && cam != null)
        {
            _cameraShake?.Complete();
            _cameraShake = cam.transform.DOShakePosition(0.15f, new Vector3(cameraShake, cameraShake, 0f), 25, 90f, false, true)
                .SetLink(cam.gameObject);
        }
    }

    // 다른 칸에 사슬이 박히면 이 칸의 사슬과 프레임도 살짝 울린다
    private void OnAnyImpact(ChainMoves source)
    {
        if (source == this || !_frame.gameObject.activeInHierarchy) return;
        RattleChains(neighborRattle);
        _frame.DOPunchRotation(new Vector3(0f, 0f, Random.Range(-neighborTwist, neighborTwist)), 0.25f, 8, 0.5f)
            .SetLink(_frame.gameObject);
    }

    // 위·왼쪽 아래·오른쪽 아래처럼 같은 간격으로 나눈 방향
    private float LinkAngle(int dirIndex) => linkBaseAngle + dirIndex * (360f / linkCount);

    // 박힌 지점에서 그 방향으로 화면 끝까지의 거리 (프레임들 컨테이너 기준).
    // 양옆 칸에서 안쪽으로 비스듬히 오면 고정 거리로는 시작점이 화면 안에 들어와 잘려 보였다
    private float DistanceToScreenEdge(Vector2 from, Vector2 dir)
    {
        Camera cam = Camera.main;
        if (cam == null) return 0f;
        Vector2 min = _linkContainer.InverseTransformPoint(cam.ViewportToWorldPoint(new Vector3(0f, 0f, cam.nearClipPlane)));
        Vector2 max = _linkContainer.InverseTransformPoint(cam.ViewportToWorldPoint(new Vector3(1f, 1f, cam.nearClipPlane)));

        float t = float.MaxValue;
        if (dir.x > 0.0001f) t = Mathf.Min(t, (max.x - from.x) / dir.x);
        else if (dir.x < -0.0001f) t = Mathf.Min(t, (min.x - from.x) / dir.x);
        if (dir.y > 0.0001f) t = Mathf.Min(t, (max.y - from.y) / dir.y);
        else if (dir.y < -0.0001f) t = Mathf.Min(t, (min.y - from.y) / dir.y);
        return t == float.MaxValue ? 0f : Mathf.Max(0f, t);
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
        frameSelection.OnShowDownStarted -= StopFlow;
        frameSelection.OnShownDown -= OnLanded;
        frameSelection.OnHoverEnter -= OnHoverEnter;
        frameSelection.OnHoverExit -= OnHoverExit;
        AnySelected -= OnAnySelected;
        AnyImpact -= OnAnyImpact;
    }
}
