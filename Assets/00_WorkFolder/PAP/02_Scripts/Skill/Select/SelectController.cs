using System;
using System.Collections.Generic;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.Commands;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Passive;
using _00_WorkFolder.PAP._02_Scripts.UI;
using _00_WorkFolder.PAP._02_Scripts.Unit;
using DG.Tweening;
using Seize.Audio;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _00_WorkFolder.PAP._02_Scripts.Skill.Select
{
    public enum CancelLayer
    {
        Caster,
        Skill,
        Info
    }
    public class SelectController : MonoBehaviour
    {
        
        public static SelectController Instance { get; private set; }

        [Header("References")] 
        [field:SerializeField] public Transform SkillSelectTrm { get; private set; }

        [SerializeField] private CanvasGroup selectGroup;
        [SerializeField] private SkillDescriptionView descriptionView;
        [SerializeField] private SkillDescriptionView enemyDescriptionView;
        
        private Unit.Unit _currentUnit;
        private UnitView _currentView;
        private SkillInstance _currentSkill;
        private SkillInstance _costPreviewSkill;

        private UnitView _currentEnemyView;
        
        private List<(CancelLayer layer,Action action)> _cancelStack = new();
        
        private bool _isEnable = true;

        // ESC로 선택을 취소한 프레임 (설정창이 같은 ESC로 열리지 않게 한다)
        public static int CancelFrame { get; private set; } = -1;

        private void Awake() => Instance = this;

        private void Update()
        {
            if (!_isEnable) return;
            if (Mouse.current.rightButton.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                OnCancel();
            }

            HandleHotkeys();
        }

        #region Hotkeys
        private void HandleHotkeys()
        {
            if (OpenUI.IsOpen || KeyBindController.IsRebinding) return;
            if (!selectGroup.blocksRaycasts) return;
            if (TurnManager.Instance.CurrentTeam != Team.Player || TurnManager.Instance.IsBusy) return;

            if (BattleInput.WasPressed(BattleInput.NextUnit))
            {
                SelectNextUnit();
                return;
            }

            for (int i = 0; i < BattleInput.Skills.Length; i++)
            {
                if (!BattleInput.WasPressed(BattleInput.Skills[i])) continue;
                SelectSkillByIndex(i);
                return;
            }
        }

        // 선택된 유닛이 없으면 첫 번째, 있으면 다음 유닛으로 바꾼다 (마지막 다음은 처음)
        private void SelectNextUnit()
        {
            List<Unit.Unit> units = TurnManager.Instance.GetUnits(Team.Player, true)
                .Where(x => !x.IsDead && SequenceManager.Instance.UnitViews.ContainsKey(x))
                .ToList();
            if (units.Count == 0) return;

            if (_currentSkill != null) CancelSkill();

            int next = (units.IndexOf(_currentUnit) + 1) % units.Count;
            Unit.Unit unit = units[next];
            SelectCaster(unit, SequenceManager.Instance.UnitViews[unit]);
        }

        // 선택된 유닛의 스킬을 위에서부터 index 번째로 고른다
        private void SelectSkillByIndex(int index)
        {
            if (_currentUnit == null || _currentView == null || _currentView.UnitUI == null) return;

            List<SkillView> views = _currentView.UnitUI.SkillViews.Values
                .Where(v => v != null)
                .OrderByDescending(v => v.SlotPos.y)
                .ToList();
            if (index >= views.Count) return;

            if (_currentSkill != null) CancelSkill();
            views[index].SkillClick();
        }
        #endregion

        public void HoverSkillView(SkillInstance inst, CurrentViewType viewType)
        {
            SkillDescriptionView view = viewType == CurrentViewType.Use ? descriptionView : enemyDescriptionView;
            view.ShowSkill(inst);

            if (viewType != CurrentViewType.Use || _currentSkill != null) return;
            var turn = TurnManager.Instance;
            if (_currentView && _currentUnit == inst._unit && _isEnable && turn &&
                turn.CurrentTeam == Team.Player && !turn.IsBusy &&
                !_currentUnit.IsStunt && !inst.OnCooldown() && inst.CanUse() && HasCost(inst))
                PreviewCost(inst);
            else
                ClearCostPreview();
        }

        public void UnHoverSkillView(CurrentViewType viewType)
        {
            SkillDescriptionView view = viewType == CurrentViewType.Use ? descriptionView : enemyDescriptionView;
            view.HideSkill();
            if (viewType == CurrentViewType.Use && _currentSkill == null)
                ClearCostPreview();
        }

        public void CloseAll()
        {
            selectGroup.blocksRaycasts = false;
            CancelAll();
            selectGroup.DOFade(0f, 0.2f);
        }

        public void ReturnAll()
        {
            selectGroup.blocksRaycasts = true;
            selectGroup.DOFade(1f, 0.2f);
        }

        public void DisableAll()
        {
            if (_currentSkill == null)
                ClearCostPreview();
            selectGroup.blocksRaycasts = false;
            _isEnable = false;
        }

        public void EnableAll()
        {
            selectGroup.blocksRaycasts = true;
            _isEnable = true;
        }
        
        #region Cancel Logic
        private void PushCancel(CancelLayer cancelLayer, Action action)
        {
            RemoveCancel(cancelLayer);
            _cancelStack.Add((cancelLayer, action));
        }
        
        private void RemoveCancel(CancelLayer layer) => _cancelStack.RemoveAll(x => x.layer == layer);

        private void OnCancel()
        {
            if (_cancelStack.Count == 0) return;
            CancelFrame = Time.frameCount;
            _cancelStack[^1].action.Invoke();
        }

        private void CancelSkill()
        {
            RemoveCancel(CancelLayer.Skill);
            _currentSkill = null;
            
            _currentView.CharacterUIOpen();
            
            ClearCostPreview();
            
            CursorManager.Instance.DeActiveTarget();
        }

        private void CancelUnit()
        {
            if (_currentUnit == null) return;
            ClearCostPreview();
            RemoveCancel(CancelLayer.Caster);
            _currentView.CharacterScaleClose();
            
            _currentView.CharacterUIClose();
            
            _currentUnit = null;
            _currentView = null;
        }

        private void CancelInfo()
        {
            if (_currentEnemyView == null) return;
            RemoveCancel(CancelLayer.Info);
            
            _currentEnemyView.CharacterScaleClose();
            _currentEnemyView.CharacterUIClose();

            _currentEnemyView = null;
        }

        private void CancelAll()
        {
            ClearCostPreview();
            _cancelStack.Clear();
            _currentSkill = null;
            
            CursorManager.Instance.DeActiveTarget();
            if (_currentView != null)
            {
                _currentView.CharacterScaleClose();
            
                _currentView.CharacterUIClose();
            }
            
            _currentUnit = null;
            _currentView = null;
            
            if (_currentEnemyView == null) return;
            
            _currentEnemyView.CharacterScaleClose();
            _currentEnemyView.CharacterUIClose();

            _currentEnemyView = null;
        }
        #endregion

        #region Select Logic
        public void UnitSelect(Unit.Unit unit, UnitView view)
        {
            if (_currentSkill == null)
            {
                SelectCaster(unit, view);
            }
            else if (_currentSkill != null)
            {
                List<Unit.Unit> targets = new List<Unit.Unit>();
                if (!CheckIsTarget(unit)) return;

                switch (CheckSkillType())
                {
                    case TargetType.AllAllies:
                    case TargetType.AllEnemies:
                        targets = TurnManager.Instance.GetUnits(unit.CurrentTeam, true).ToList();
                        break;
                    
                    case TargetType.Opponent:
                    case TargetType.Self: 
                        targets.Add(unit);
                        break;
                }
                
                ClearCostPreview();

                SkillCommand command = new SkillCommand(_currentUnit, targets, _currentSkill);
                TurnManager.Instance.Submit(command);
                view.CharacterScaleClose();
                CancelAll();
            } 
        }
        
        public void SelectEnemyInfo(UnitView view)
        {
            if (_currentEnemyView == view) return;
                        
            if (_currentEnemyView != null)
                CancelInfo();
            
            PushCancel(CancelLayer.Info, CancelInfo);

            
            _currentEnemyView = view;
            _currentEnemyView.CharacterUIOpen();
            SeizeAudio.Instance?.PlayWindowOpen();
        }
        
        private void SelectCaster(Unit.Unit unit, UnitView view)
        {
            if (unit.CurrentTeam != Team.Player) return;
            if (TurnManager.Instance.CurrentTeam == Team.Enemy) return;
            if (unit == _currentUnit) return;
            
            CancelUnit();
            
            _currentUnit = unit;
            _currentView = view;
            
            _currentView.CharacterUIOpen();
            _currentView.CharacterScaleOpen();
            SeizeAudio.Instance?.PlayWindowOpen();
            PushCancel(CancelLayer.Caster, CancelUnit);
        }

        public bool SkillSelect(SkillInstance instance)
        {
            if (_currentUnit == null) return false;
            if (TurnManager.Instance.CurrentTurn == 0) return false;
            if (_currentUnit.IsStunt)
            {
                if (_currentView != null)
                    NotifyUI.Instance.ShowNotify(NotifyTexts.RandomRollStrings(NotifyTexts.StuntNotify), _currentView.transform.position);
                return false;
            }
            if (instance.OnCooldown() || !instance.CanUse()) return false;
            if (!HasCost(instance)) return false;
            _currentSkill = instance;
            _currentView.CharacterUIClose();
            PreviewCost(instance);
            CursorManager.Instance.ActiveTarget();
            SeizeAudio.Instance?.PlaySkillSelect();

            PushCancel(CancelLayer.Skill, CancelSkill);
            return true;
        }

        private bool HasCost(SkillInstance instance) =>
            _currentUnit.Cost + PublicCostManager.Instance.GetTeamCost(_currentUnit.CurrentTeam) >= instance.CurrentCost;

        private void PreviewCost(SkillInstance instance)
        {
            if (_costPreviewSkill == instance) return;
            ClearCostPreview();
            if (instance.CurrentCost <= 0) return;

            _costPreviewSkill = instance;
            _currentView.DrawNeedCost(instance.CurrentCost);
            PublicCostManager.Instance.ShowDiscost(_currentUnit.CurrentTeam, _currentUnit.Cost - instance.CurrentCost);
        }

        private void ClearCostPreview()
        {
            if (_costPreviewSkill == null) return;
            _costPreviewSkill = null;
            if (_currentView) _currentView.ReturnCost();
            PublicCostManager.Instance?.HideDiscost();
        }

        #endregion

        #region CheckRegion
        public bool CheckIsTarget(Unit.Unit unit)
        {
            if (_currentSkill == null) return false;
            if (_currentSkill.data.TargetType == TargetType.Self && _currentUnit != unit) return false;
            if ((_currentSkill.data.TargetType == TargetType.AllAllies || _currentSkill.data.TargetType == TargetType.Ally) && 
                _currentUnit.CurrentTeam != unit.CurrentTeam) return false;
            if ((_currentSkill.data.TargetType == TargetType.Opponent || _currentSkill.data.TargetType == TargetType.AllEnemies) &&
                _currentUnit.CurrentTeam == unit.CurrentTeam) return false;        
            return true;
        }

        public TargetType CheckSkillType()
        {
            return _currentSkill == null ? TargetType.Self : _currentSkill.data.TargetType;
        }

        public bool CurrentIsTarget(UnitView view)
        {
            return _currentView == view || _currentEnemyView == view;
        }

        public bool IsEnemyHasSelected() => _currentEnemyView != null;
        public bool IsUnitHasSelected() => _currentUnit != null;

        public bool IsEquipSkill()
        {
            return _currentSkill != null;
        }
        #endregion
    }
}
