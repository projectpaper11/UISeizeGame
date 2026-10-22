using System.Collections.Generic;
using _00_WorkFolder.PAP._02_Scripts.Effect;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.SO;
using _00_WorkFolder.PAP._02_Scripts.UI;
using _00_WorkFolder.PAP._02_Scripts.UI.StatusEffect;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Febucci.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

namespace _00_WorkFolder.PAP._02_Scripts.Unit
{
    public class UnitView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [field: SerializeField] public Transform EffectTrm { get; private set; }
        [SerializeField] private SortingGroup group;
        [SerializeField] private Transform profileTrm;
        [SerializeField] private TextMeshPro nameText;
        [SerializeField] private TypewriterByCharacter attackWriter;
        [SerializeField] private HealthBarUI healthBar;
        [SerializeField] private DamageUI damageUI;
        [SerializeField] private List<CostVisual> costVisuals;
        [SerializeField] private SpriteRenderer deadEffect;
        public AbstractUnitUI UnitUI { get; private set; }
        public StatusFrameView StatusFrameView { get; private set; }

        private UnitProfile _profile;
        private Unit _unit;
        private bool _hovered;
        private static readonly int _fillAmountHash = Shader.PropertyToID("_FillAmount");

        private void Update()
        {
            if (!TurnManager.Instance.IsBusy && TurnManager.Instance.CurrentTeam != Team.Enemy)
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
            SequenceManager.Instance.RegisterUnit(_unit, this);

            if (unit.CurrentTeam == Team.Player)
            {
                UnitUI = transform.AddComponent<PlayerUnitUI>();
            }
            else if (unit.CurrentTeam == Team.Enemy)
            {
                UnitUI = transform.AddComponent<EnemyUnitUI>();
            }

            UnitUI?.Initialize(_unit, this);

            StatusFrameView = view;

            StatusFrameView.Initialize(_unit);

            StatusFrameView.transform.position = transform.position;

            damageUI.Initialize(_unit);

            nameText.SetText(_unit.Data.unitName);
            attackWriter.ShowText(_unit.Data.damage.ToString());
            healthBar.Initialize(unit);
            DrawHealth(_unit.MaxHealth);
            _profile = Instantiate(_unit.Data.profile, profileTrm);
            DrawMaxCost();
            DrawChargeCost();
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


        public void DrawHealth(int health)
        {
            healthBar.ChangeFillBar((float)health / _unit.MaxHealth, health);
        }

        public void DeadMotion()
        {
            deadEffect.DOFade(1f, 0.25f);
            deadEffect.transform.DOScale(1f, 0.25f).SetEase(Ease.OutExpo);
        }

    public void DrawDamage(int damage)
        {
            attackWriter.ShowText(damage.ToString());
        }
        
        #region FeedbackMoveset

        public async UniTask Lunge(Vector3 pos, float speed)
        {
            group.sortingOrder = 1;
            await transform.DOMove(pos, 0.35f * 1/speed).SetEase(Ease.InQuart).AsyncWaitForCompletion();
        }

        public async UniTask Return(Vector3 pos, float speed)
        {
            await transform.DOMove(pos, 0.8f * 1/speed).SetEase(Ease.OutQuart).AsyncWaitForCompletion();
            group.sortingOrder = 0;
        }

        public async UniTask Knockback(Vector3 pos, float speed)
        {
            await transform.DOMove(pos, 0.3f * 1/speed).SetEase(Ease.OutQuart).AsyncWaitForCompletion();
        }

        public async UniTask KnockbackReturn(Vector3 pos, float speed)
        {
            await transform.DOMove(pos, 0.3f * 1/speed).SetEase(Ease.InQuart).AsyncWaitForCompletion();
        }
        #endregion
        
        #region UIFeedbacks

        public void CharacterScaleClose()
        {
            transform.DOScale(1f,0.2f).SetEase(Ease.OutExpo);
        }

        public void CharacterScaleOpen()
        {
            transform.DOScale(1.1f,0.2f).SetEase(Ease.OutExpo);
        }

        public void CharacterUIOpen()
        {
            UnitUI.Open();
        }

        public void CharacterUIClose()
        {
            UnitUI.Close();
        }
        #endregion

        public void ChangeCharacter(int index)
        {
            _profile.ChangeSprite(index);
        }
        
        #region PointerEvents
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (TurnManager.Instance.CurrentTeam == Team.Enemy) return;
            if (TurnManager.Instance.IsBusy) return;
            if (_unit.CurrentTeam == Team.Player || SelectController.Instance.IsEquipSkill())
            {
                SelectController.Instance.UnitSelect(_unit, this);
            }
            else if (_unit.CurrentTeam == Team.Enemy)
            {
                SelectController.Instance.SelectEnemyInfo(this);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            
            if (SelectController.Instance.CheckIsTarget(_unit))
                CursorManager.Instance.AnchorTarget(transform);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            
            CursorManager.Instance.AnchorTarget(null);
        }
        #endregion
    }
}