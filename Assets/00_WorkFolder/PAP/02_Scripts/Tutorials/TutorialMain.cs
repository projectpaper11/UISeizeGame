using Febucci.UI;
using MainSystems.ScriptSystem.Graph;
using MainSystems.WriteSystem;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.Tutorials
{
    public class TutorialMain : MonoBehaviour
    {
        [SerializeField] private CutsceneCommandHandler commandHandler;

        [Header("Cutscenes")]
        [SerializeField] private CutsceneGraph graph1;
        [SerializeField] private TypewriterByCharacter writer;

        private void Start()
        {
            commandHandler.StartCutscene(graph1);
            commandHandler.OnEndCutscene += HandleOnEndCutscene;
        }

        private void HandleOnEndCutscene()
        {
            writer.ShowText("대상을 강탈 하세요.");
        }
    }
}
