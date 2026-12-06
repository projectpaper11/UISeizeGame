using System.Collections;
using System.Linq;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.Skill;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;
using _00_WorkFolder.PAP._02_Scripts.UI;
using DG.Tweening;
using Febucci.UI;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Tutorials
{
    public class TutorialMain2 : MonoBehaviour
    {
        [SerializeField] private CanvasGroup titleGroup;
        [SerializeField] private TypewriterByCharacter writer;
        [SerializeField] private TutorialPointer pointer;
        [SerializeField] private Transform seizeButton;
        [SerializeField] private Transform enemy;
        [SerializeField] private Transform turnButton;
        [SerializeField] private Transform player;
        [SerializeField] private TurnPassUI turnBanner;

        [Header("Guide pages")]
        [SerializeField] private CanvasGroup seizeGuide;
        [SerializeField] private CanvasGroup turnGuide;
        [SerializeField] private CanvasGroup skillGuide;
        [SerializeField] private CanvasGroup skillManagementGuide;
        [SerializeField] private CanvasGroup statusGuide;
        [SerializeField] private CanvasGroup progressionGuide;
        [SerializeField] private CanvasGroup ascensionGuide;

        private CanvasGroup _activePage;
        private bool _readCombatGuides;
        private string _goal;
        internal bool CanStartTurn { get; private set; }

        private void Awake() => BattleInput.TutorialGuideOpen = true;

        private IEnumerator Start()
        {
            pointer.Hide();
            yield return titleGroup.DOFade(0f, 1f).SetLink(gameObject).WaitForCompletion(returnCustomYieldInstruction: true);
            titleGroup.blocksRaycasts = false;

            var seize = SeizeMainManager.Instance;
            var turn = TurnManager.Instance;
            var selection = SelectController.Instance;

            yield return ShowPage(seizeGuide);
            SkillInstance acquiredSkill = null;
            while (acquiredSkill == null)
            {
                if (turn.BattleEnded) yield break;
                acquiredSkill = seize.mainUnit.SkillInstances.FirstOrDefault();
                if (acquiredSkill != null) break;

                if (seize.CurrentEnable && selection.IsEnemyHasSelected())
                    ShowGoal("강조된 적 스킬 ‘기본 타격’을 클릭하세요.", FindSkillTarget(Team.Enemy, enemy), 520, 180);
                else if (seize.CurrentEnable)
                    ShowGoal("적을 클릭해 스킬을 펼치세요.", enemy, 610, 610);
                else if (seize.CanInteract())
                    ShowGoal("왼쪽의 ‘강탈’ 버튼을 누르세요.", seizeButton, 430, 245);
                yield return null;
            }

            ClearGoal();
            yield return new WaitUntil(() => !seize.SeizeMotion);
            yield return ShowPage(turnGuide);
            CanStartTurn = true;
            ShowGoal("‘턴 종료’를 눌러 첫 턴을 시작하세요.", turnButton, 355, 145);
            yield return new WaitUntil(() => turn.CurrentTurn > 0);

            ClearGoal();
            BattleInput.TutorialGuideOpen = true;
            yield return new WaitUntil(() => turn.BattleEnded ||
                (turn.CurrentTeam == Team.Player && !turn.IsBusy && !turnBanner.IsAnimating));
            if (turn.BattleEnded)
            {
                BattleInput.TutorialGuideOpen = false;
                yield break;
            }
            yield return ShowPage(skillGuide);

            while (acquiredSkill.battleUseCount == 0 && !turn.BattleEnded)
            {
                if (turn.CurrentTeam != Team.Player || turn.IsBusy)
                    ClearGoal();
                else if (selection.IsEquipSkill())
                    ShowGoal("적을 클릭해 공격하세요.", enemy, 610, 610);
                else if (selection.IsUnitHasSelected())
                    ShowGoal("‘기본 타격’에 마우스를 올려 본 뒤 클릭하세요.", FindSkillTarget(Team.Player, player), 520, 180);
                else
                    ShowGoal("내 캐릭터를 클릭해 스킬을 펼치세요.", player, 610, 610);
                yield return null;
            }

            ClearGoal();
            yield return new WaitUntil(() => turn.BattleEnded || (turn.CurrentTeam == Team.Player && !turn.IsBusy));
            if (turn.BattleEnded) yield break;

            yield return ReadCombatGuides();
            ShowGoal("‘기본 타격’으로 적을 쓰러뜨리세요. 코스트가 모자라면 턴을 넘기세요.");
        }

        private IEnumerator ReadCombatGuides()
        {
            yield return ShowPage(skillManagementGuide);
            yield return ShowPage(statusGuide);
            _readCombatGuides = true;
        }

        internal IEnumerator ShowAfterVictory()
        {
            ClearGoal();
            if (!_readCombatGuides) yield return ReadCombatGuides();
            yield return ShowPage(progressionGuide);
            yield return ShowPage(ascensionGuide);
        }

        private IEnumerator ShowPage(CanvasGroup page)
        {
            ClearGoal();
            BattleInput.TutorialGuideOpen = true;
            _activePage = page;
            page.blocksRaycasts = true;
            yield return page.DOFade(1f, 0.2f).SetLink(gameObject).WaitForCompletion(returnCustomYieldInstruction: true);

            page.interactable = true;
            yield return new WaitUntil(() => !page.interactable);

            yield return page.DOFade(0f, 0.18f).SetLink(gameObject).WaitForCompletion(returnCustomYieldInstruction: true);
            page.blocksRaycasts = false;
            _activePage = null;
            BattleInput.TutorialGuideOpen = false;
        }

        public void NextTutorial()
        {
            if (_activePage && _activePage.interactable)
                _activePage.interactable = false;
        }

        private void ShowGoal(string text, Transform target = null, float width = 0f, float height = 0f)
        {
            if (_goal != text)
            {
                _goal = text;
                writer.ShowText(text);
            }

            if (target) pointer.Focus(target, new Vector2(width, height));
            else pointer.Hide();
        }

        private void ClearGoal() => ShowGoal(string.Empty);

        private static Transform FindSkillTarget(Team team, Transform fallback)
        {
            foreach (var entry in SequenceManager.Instance.UnitViews)
            {
                if (entry.Key.CurrentTeam != team || !entry.Value || !entry.Value.UnitUI) continue;
                foreach (var skillView in entry.Value.UnitUI.SkillViews.Values)
                    if (skillView) return skillView.HighlightRoot;
            }

            return fallback;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            BattleInput.TutorialGuideOpen = false;
        }
    }
}
