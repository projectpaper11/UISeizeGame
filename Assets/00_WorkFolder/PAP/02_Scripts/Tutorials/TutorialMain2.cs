using MainSystems.WriteSystem;
using UnityEngine;
using Febucci.UI;
using DG.Tweening;
using System.Collections;
using Cysharp.Threading.Tasks;
using _00_WorkFolder.PAP._02_Scripts.SeizeSystem;
using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using _00_WorkFolder.PAP._02_Scripts.Skill.Select;

namespace _00_WorkFolder.PAP._02_Scripts.Tutorials
{
    public class TutorialMain2 : MonoBehaviour
    {
        [SerializeField] private CutsceneCommandHandler commandHandler;

        [Header("Cutscenes")]
        [SerializeField] private CanvasGroup titleGroup;
        [SerializeField] private TypewriterByCharacter writer;
        [SerializeField] private TutorialPointer pointer;
        [Header("TutorialPointers")]
        [SerializeField] private Transform[] targetPointers;
        [Header("Dictionary")]
        [SerializeField] private CanvasGroup[] dictGroups;

        private IEnumerator tutorialEnumerator;

        private delegate bool NeedHandler();
        private NeedHandler currentNeed;


        private void Start()
        {
            tutorialEnumerator = TutorialCycle();
            Sequence seq = DOTween.Sequence();
            seq.Append(titleGroup.DOFade(0f, 1f));
            seq.AppendCallback(() => {
                tutorialEnumerator.MoveNext();
                titleGroup.blocksRaycasts = false;
            });
        }

        private IEnumerator TutorialCycle()
        {
            writer.ShowText("목표 : 강탈");
            pointer.MoveTargetPosition(targetPointers[0].position);
            currentNeed = () => SeizeMainManager.Instance.CurrentEnable;
            yield return null;
            pointer.MoveTargetPosition(targetPointers[1].position);
            pointer.ScalingTarget(new Vector3(1.5f, 1.5f, 1.5f));
            currentNeed = () => SelectController.Instance.IsEnemyHasSelected();
            yield return null;
            pointer.MoveTargetPosition(targetPointers[1].position + new Vector3(-3.35f, 1.5f, 0));
            pointer.ScalingTarget(new Vector3(1.25f, 0.75f, 1.5f));
            currentNeed = () => TurnManager.Instance.GetUnits(Team.Player, true)[0].SkillInstances.Count != 0;
            yield return null;
            dictGroups[0].DOFade(1f, 0.25f);
            dictGroups[0].blocksRaycasts = true;
            yield return null;
            dictGroups[0].DOFade(0f, 0.25f);
            dictGroups[0].blocksRaycasts = false;
            writer.ShowText("목표 : 턴 종료");
            pointer.ScalingTarget(new Vector3(1f, 1f, 1f));
            pointer.MoveTargetPosition(targetPointers[2].position);
            currentNeed = () => TurnManager.Instance.CurrentTurn == 1;
            yield return null;
            dictGroups[1].DOFade(1f, 0.25f);
            dictGroups[1].blocksRaycasts = true;
            yield return null;
            dictGroups[1].DOFade(0f, 0.25f);
            dictGroups[1].blocksRaycasts = false;
            writer.ShowText("목표 : <color=#F55>공격</color>");
            pointer.ScalingTarget(new Vector3(1.5f, 1.5f, 1.5f));
            pointer.MoveTargetPosition(targetPointers[3].position);
            currentNeed = () => SelectController.Instance.IsUnitHasSelected();
            yield return null;
            pointer.MoveTargetPosition(targetPointers[3].position + new Vector3(-3.35f, 1.5f, 0));
            pointer.ScalingTarget(new Vector3(1.25f, 0.75f, 1.5f));
            currentNeed = () => SelectController.Instance.IsEquipSkill();
            yield return null;
            pointer.ScalingTarget(new Vector3(1.5f, 1.5f, 1.5f));
            pointer.MoveTargetPosition(targetPointers[1].position);
            currentNeed = () => SequenceManager.Instance.IsPlaying;
            yield return null;
            dictGroups[2].DOFade(1f, 0.25f);
            dictGroups[2].blocksRaycasts = true;
            yield return null;
            dictGroups[2].DOFade(0f, 0.25f);
            dictGroups[2].blocksRaycasts = false;
            pointer.FadeTarget(true);

            // 진행·스킬 관리·상태효과·승천·조작 설명을 차례로 보여 준다
            for (int i = 3; i < dictGroups.Length; i++)
            {
                dictGroups[i].DOFade(1f, 0.25f).ToUniTask().Forget();
                dictGroups[i].blocksRaycasts = true;
                yield return null;
                dictGroups[i].DOFade(0f, 0.25f).ToUniTask().Forget();
                dictGroups[i].blocksRaycasts = false;
            }
            writer.ShowText("목표 : <color=#F55>나아가기</color>");
        }

        public void NextTutorial()
        {
            tutorialEnumerator.MoveNext();
        }

        private void Update()
        {
            if (currentNeed != null && currentNeed())
            {
                currentNeed = null;
                tutorialEnumerator.MoveNext();
            }
        }
    }
}
