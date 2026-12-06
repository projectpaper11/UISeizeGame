using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.PresentActions;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.StatusEffects;
using _00_WorkFolder.PAP._02_Scripts.UI;
using _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Febucci.UI;
using MoreMountains.Feedbacks;
using Seize.Audio;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public class UnitView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private SortingGroup group;
        [SerializeField] private Transform profileTrm;
        [SerializeField] private TextMeshPro nameText;
        [SerializeField] private TypewriterByCharacter attackWriter;
        [SerializeField] private HealthBarUI healthBar;
        [SerializeField] private DamageUI damageUI;
        [SerializeField] private List<CostVisual> costVisuals;
        [SerializeField] private SpriteRenderer deadEffect;
        [SerializeField] private SpriteRenderer shadow;
        public AbstractUnitUI UnitUI { get; protected set; }
        public StatusFrameView StatusFrameView { get; private set; }

        private UnitProfile _profile;
        private Unit _unit;
        private bool _hovered;
        private static readonly int _fillAmountHash = Shader.PropertyToID("_FillAmount");
        
        private const float DimBrightness = 0.4f;
        private const float VanishDelay = 0.6f;
        private const float VanishDuration = 0.3f;
        private const float VanishSoundLead = 0.08f;
        private static readonly HashSet<UnitView> _uiOpenViews = new HashSet<UnitView>();
        private static readonly int MaterialColorProperty = Shader.PropertyToID("_Color");
        private SpriteRenderer[] _dimSprites;
        private TMP_Text[] _dimTexts;
        private Color[] _spriteBase;    
        private Color[] _textBase;
        private float _dimAmount;
        private Tween _dimTween;
        private MaterialPropertyBlock _mpb;
        private Vector3 originPos;

        private const int OpenSortOrder = 4;
        private const int MainSortOrder = 4;
        private const int LungeSortBoost = 5;
        private const float ChainCloseTime = 0.3f;
        private int _sortBoost;
        private GameObject _statusFrameObj;

        protected virtual void Update()
        {
            if (!TurnManager.Instance.IsBusy && TurnManager.Instance.CurrentTeam != Team.Enemy && !_unit.IsDead)
            {
                if (_hovered)
                    CharacterScaleOpen();
                else
                {
                    if (SelectController.Instance.CurrentIsTarget(this)) return;
                    CharacterScaleClose();
                }
            }
        }

        public void Initialize(Unit unit, StatusFrameView view)
        {
            _unit = unit;
            _mpb = new MaterialPropertyBlock();
            SequenceManager.Instance.RegisterUnit(_unit, this);
            RefreshSorting();

            if (unit.CurrentTeam == Team.Player)
            {
                UnitUI = transform.AddComponent<PlayerUnitUI>();
                _mpb.SetColor(MaterialColorProperty,new Color(1, 1f, 1f));
            }
            else if (unit.CurrentTeam == Team.Enemy)
            {
                InitEnemyUI();
            }
            shadow.SetPropertyBlock(_mpb);

            UnitUI?.Initialize(_unit, this);

            StatusFrameView = view;
            _statusFrameObj = view.gameObject;

            StatusFrameView.Initialize(_unit);

            StatusFrameView.transform.position = transform.position;

            damageUI.Initialize(_unit);
            

            nameText.SetText(_unit.Data.unitName);
            attackWriter.ShowText(_unit.Damage.ToString());
            healthBar.Initialize(unit);
            DrawHealth(_unit.MaxHealth);
            _profile = Instantiate(_unit.Data.profile, profileTrm);
            DrawMaxCost();
            DrawChargeCost();

            if (unit.Data.OpenEffect != null)
                PlayOpenEffectAsync(unit.Data.OpenEffect).Forget();

            originPos = transform.position;
        }

        // 최종전 시작처럼 막간 대사가 먼저 나오는 경우, 대사가 끝나고 화면이 걷힌 뒤에 등장 연출을 튼다
        private async UniTaskVoid PlayOpenEffectAsync(MMF_Player prefab)
        {
            if (StoryInterlude.IsPlaying)
                await UniTask.WaitUntil(() => !StoryInterlude.IsPlaying,
                    cancellationToken: this.GetCancellationTokenOnDestroy());

            MMF_Player player = Instantiate(prefab, transform.position, Quaternion.identity);
            player.PlayFeedbacks();
        }

        protected virtual void InitEnemyUI()
        {
            UnitUI = transform.AddComponent<EnemyUnitUI>();
            _mpb.SetColor(MaterialColorProperty, new Color(1, 0.5f, 0.5f));
        }

        internal Vector3 ShowFrozenIce(Sprite shell, StatusInstance actionBlock)
        {
            if (!_profile) return transform.position;

            var portrait = _profile.GetComponentInChildren<SpriteRenderer>();
            if (!portrait || !portrait.sprite) return _profile.transform.position;

            Bounds bounds = GetVisiblePortraitBounds(portrait);
            if (shell && bounds.size.x > 0f && bounds.size.y > 0f)
                FrozenIceView.Show(_profile.transform, portrait, bounds, shell, actionBlock);

            return bounds.center;
        }

        internal Vector3 GetHitPosition()
        {
            var portrait = _profile ? _profile.PortraitRenderer : null;
            Vector3 position = portrait && portrait.sprite
                ? GetVisiblePortraitBounds(portrait).center
                : transform.position + Vector3.up * 0.7f;
            position.z = transform.position.z - 0.05f;
            return position;
        }

        private Bounds GetVisiblePortraitBounds(SpriteRenderer portrait)
        {
            Bounds bounds = portrait.bounds;
            if (portrait.maskInteraction == SpriteMaskInteraction.VisibleInsideMask)
            {
                var mask = _profile.GetComponentInChildren<SpriteMask>();
                if (mask && mask.enabled && mask.sprite)
                    bounds = mask.bounds;
            }

            return bounds;
        }

        public PresentAction PrepareSummonEntrance(float delay, float duration, float height, FeedbackAction arrivalFeedback = null)
        {
            return new SummonEntranceAction(_profile.gameObject, profileTrm, delay, duration, height, arrivalFeedback);
        }

        public void DrawMaxCost()
        {
            for (int i = 0; i < _unit.MaxCost; i++)
            {
                costVisuals[i].EnableCost();
            }

            for (int i = _unit.MaxCost; i < costVisuals.Count; i++)
            {
                costVisuals[i].DisableCost();
            }
        }

        public void DrawChargeCost()
        {
            for (int i = 0; i < _unit.Cost; i++)
            {
                costVisuals[i].Charge();
            }

            for (int i = _unit.Cost; i < _unit.MaxCost; i++)
            {
                costVisuals[i].Use();
            }
        }

        public void ReturnCost()
        {
            for (int i = 0; i < _unit.Cost; i++)
            {
                costVisuals[i].UnNeedCost();
            }

        }

        public void DrawNeedCost(int cost)
        {
            for (int i = _unit.Cost; i > Mathf.Max(0, _unit.Cost - cost); i--)
            {
                costVisuals[i-1].NeedCost();
            }
        }


        public void DrawHealth(int health)
        {
            healthBar.ChangeFillBar((float)health / _unit.MaxHealth, health);
        }

        public void DeadMotion()
        {
            _dimTween?.Kill();
            _dimAmount = 0f;
            _uiOpenViews.Remove(this);
            RefreshSorting();
            _unit.SetDead();
            SeizeAudio.Instance?.PlayUnitDeath();
            Destroy(StatusFrameView);
            TurnManager.Instance.MoveToDead(_unit);
            foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
            {
                sr.DOColor(new Color(0.6f, 0.6f, 0.6f, sr.color.a), 0.5f).OnComplete(() => UnitUI.ClearAllUI());
            }
            deadEffect.DOKill();
            deadEffect.DOColor(new Color(1,1,1,1), 0.25f).SetEase(Ease.OutExpo);
            deadEffect.transform.DOScale(1f, 0.25f).SetEase(Ease.OutExpo);
            DrawHealth(0);
        }

        public void Vanish(System.Action onComplete)
        {
            DG.Tweening.Sequence seq = DOTween.Sequence().SetLink(gameObject);
            seq.InsertCallback(VanishDelay - VanishSoundLead, () => SeizeAudio.Instance?.PlayUnitVanish());
            foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
                seq.Insert(VanishDelay, sr.DOFade(0f, VanishDuration));
            foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>())
                seq.Insert(VanishDelay, DOTween.To(() => text.alpha, a => text.alpha = a, 0f, VanishDuration));
            Color shadowColor = _mpb.GetColor(MaterialColorProperty);
            seq.Insert(VanishDelay, DOTween.To(() => shadowColor.a, a =>
            {
                shadowColor.a = a;
                _mpb.SetColor(MaterialColorProperty, shadowColor);
                shadow.SetPropertyBlock(_mpb);
            }, 0f, VanishDuration));
            seq.InsertCallback(VanishDelay + VanishDuration, () => onComplete?.Invoke());
        }

        public void Cleanup()
        {
            UnitUI?.ClearAllUI();
            if (_statusFrameObj != null) Destroy(_statusFrameObj);
            foreach (Component c in GetComponentsInChildren<Component>(true))
                DOTween.Kill(c);
            Destroy(gameObject);
        }

    public void DrawDamage(int damage)
        {
            attackWriter.ShowText(damage.ToString());
        }
        
        #region FeedbackMoveset

        public async UniTask Lunge(Vector3 pos, float speed, TweenCallback playSound = null)
        {
            _sortBoost = LungeSortBoost;
            RefreshSorting();
            Tween motion = transform.DOMove(pos, 0.35f / speed).SetEase(Ease.InQuart);
            await SequenceManager.WithSkillSoundLead(motion, playSound).AsyncWaitForCompletion();
        }

        public async UniTask Return(Vector3 pos, float speed)
        {
            await transform.DOMove(originPos, 0.8f * 1/speed).SetEase(Ease.OutQuart).AsyncWaitForCompletion();
            _sortBoost = 0;
            RefreshSorting();
        }

        private void RefreshSorting()
        {
            int order = _unit.Data.isMain ? MainSortOrder : _uiOpenViews.Contains(this) ? OpenSortOrder : 0;
            group.sortingOrder = order + _sortBoost;
        }

        private Tween _scaleTween;

        public async UniTask ScaleTo(float scale, float duration, Ease ease)
        {
            _scaleTween?.Kill();
            _scaleTween = transform.DOScale(scale, duration).SetEase(ease).SetLink(gameObject);
            await _scaleTween.AsyncWaitForCompletion();
        }

        public void HurtProfile()
        {
            _profile.KnockbackProfile();
        }

        public async UniTask Knockback(Vector3 pos, float speed)
        {
            await transform.DOMove(pos, 0.3f * 1/speed).SetEase(Ease.OutQuart).AsyncWaitForCompletion();
        }

        public async UniTask KnockbackReturn(Vector3 pos, float speed)
        {
            await transform.DOMove(pos, 0.3f * 1/speed).SetEase(Ease.InQuart).AsyncWaitForCompletion();
        }

        public void SeizeGain()
        {
            Vector3 baseScale = profileTrm.localScale;
            profileTrm.DOPunchScale(new Vector3(0.12f, -0.1f, 0f), 0.3f, 7, 0.6f)
                .SetLink(profileTrm.gameObject)
                .OnKill(() => { if (profileTrm != null) profileTrm.localScale = baseScale; });
        }

        // 튜토리얼 강탈 연출용: 이름과 프로필(모습)을 바꾼다
        public TextMeshPro NameText => nameText;
        public Transform ProfileTrm => profileTrm;

        public UnitProfile ChangeProfile(UnitProfile prefab)
        {
            if (_profile) Destroy(_profile.gameObject);
            _profile = Instantiate(prefab, profileTrm);
            return _profile;
        }

        #endregion
        
        #region UIFeedbacks

        public void CharacterScaleClose()
        {
            transform.DOScale(1f,0.2f).SetEase(Ease.OutExpo);
        }

        public void CharacterScaleOpen()
        {
            if (!_unit.IsStunt)
            {
                transform.DOScale(1.1f,0.2f).SetEase(Ease.OutExpo);
            }
        }

        public void CharacterUIOpen()
        {
            UnitUI.Open();
            _uiOpenViews.Add(this);
            RefreshSorting();
            RefreshDimAll();
        }

        public void CharacterUIClose()
        {
            UnitUI.Close();
            _uiOpenViews.Remove(this);
            DOVirtual.DelayedCall(ChainCloseTime, RefreshSorting).SetLink(gameObject);
            RefreshDimAll();
        }

        private static void RefreshDimAll()
        {
            foreach (UnitView view in SequenceManager.Instance.UnitViews.Values)
            {
                if (view == null) continue;
                bool teamHasOpen = false;
                foreach (UnitView open in _uiOpenViews)
                {
                    if (open._unit.CurrentTeam == view._unit.CurrentTeam) { teamHasOpen = true; break; }
                }
                view.SetDim(teamHasOpen && !_uiOpenViews.Contains(view));
            }
        }

        private void SetDim(bool dim)
        {
            float target = dim && !_unit.IsDead ? 1f : 0f;
            if (_dimTween == null && Mathf.Approximately(_dimAmount, target)) return;

            if (_dimAmount <= 0f && target > 0f) CaptureDimBase();
            if (_dimSprites == null) return;

            _dimTween?.Kill();
            _dimTween = DOTween.To(() => _dimAmount, ApplyDim, target, 0.2f).OnComplete(() => _dimTween = null);
            UnitUI.SetDim(target > 0f);
        }

        private void CaptureDimBase()
        {
            _dimSprites = GetComponentsInChildren<SpriteRenderer>(true);
            _dimTexts = GetComponentsInChildren<TMP_Text>(true);
            _spriteBase = new Color[_dimSprites.Length];
            _textBase = new Color[_dimTexts.Length];
            for (int i = 0; i < _dimSprites.Length; i++) _spriteBase[i] = _dimSprites[i].color;
            for (int i = 0; i < _dimTexts.Length; i++) _textBase[i] = _dimTexts[i].color;
        }

        private void ApplyDim(float amount)
        {
            _dimAmount = amount;
            float m = Mathf.Lerp(1f, DimBrightness, amount);
            for (int i = 0; i < _dimSprites.Length; i++)
            {
                SpriteRenderer sr = _dimSprites[i];
                if (sr == null) continue;
                Color c = _spriteBase[i];
                sr.color = new Color(c.r * m, c.g * m, c.b * m, sr.color.a);
            }
            for (int i = 0; i < _dimTexts.Length; i++)
            {
                TMP_Text text = _dimTexts[i];
                if (text == null) continue;
                Color c = _textBase[i];
                text.color = new Color(c.r * m, c.g * m, c.b * m, text.color.a);
            }
        }

        private void OnDestroy()
        {
            _dimTween?.Kill();
            _uiOpenViews.Remove(this);
        }
        #endregion

        public void ChangeCharacter(int index)
        {
            _profile.ChangeSprite(index);
        }
        
        #region PointerEvents
        public void OnPointerClick(PointerEventData eventData)
        {
            if (BattleInput.TutorialGuideOpen || eventData.button != PointerEventData.InputButton.Left) return;
            if (TurnManager.Instance.CurrentTeam == Team.Enemy) return;
            if (TurnManager.Instance.IsBusy) return;
            if (_unit.IsDead) return;
            if (_unit.CurrentTeam == Team.Player || SelectController.Instance.IsEquipSkill())
            {
                SelectController.Instance.UnitSelect(_unit, this);
            }
            else if (_unit.CurrentTeam == Team.Enemy)
            {
                SelectController.Instance.SelectEnemyInfo(this);
            }
        }

        public virtual void OnPointerEnter(PointerEventData eventData)
        {
            if (_unit.IsDead) return;
            _hovered = true;
            
            if (SelectController.Instance.CheckIsTarget(_unit))
                switch (SelectController.Instance.CheckSkillType())
                {
                    case TargetType.AllAllies:
                    case TargetType.AllEnemies:
                        List<Transform> targetTrms = new List<Transform>();
                        foreach (Unit unit in TurnManager.Instance.GetUnits(_unit.CurrentTeam, true))
                        {
                            targetTrms.Add(SequenceManager.Instance.UnitViews[unit].transform);
                        }
                        CursorManager.Instance.AnchorTargets(targetTrms); 
                        break;
                    
                    case TargetType.Opponent:
                    case TargetType.Self: 
                        CursorManager.Instance.AnchorTarget(transform); 
                        break;
                }
        }

        public virtual void OnPointerExit(PointerEventData eventData)
        {
            if (_unit.IsDead) return;
            _hovered = false;
            if (SelectController.Instance.CheckIsTarget(_unit))
                switch (SelectController.Instance.CheckSkillType())
                {
                    case TargetType.AllAllies:
                    case TargetType.AllEnemies:
                        CursorManager.Instance.AnchorTargets(null); 
                        break;
                    
                    case TargetType.Opponent:
                    case TargetType.Self: 
                    case TargetType.Ally:
                        CursorManager.Instance.AnchorTarget(null);
                        break;
                }
        }


        #endregion
    }
}
