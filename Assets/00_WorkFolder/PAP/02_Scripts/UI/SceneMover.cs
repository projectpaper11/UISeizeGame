using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class SceneMover : MonoBehaviour
    {
        [SerializeField] private SceneIndex targetSceneIndex;
        public void MoveSceneFade()
        {
            if (FadeManager.Instance != null)
                FadeManager.Instance.FadeInMoveNextScene((int)targetSceneIndex);
        }
    }
}