using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class SceneMoverMenu : MonoBehaviour
    {
        [SerializeField] private SceneIndex targetScene;
        public void MoveScene()
        {
            MainMenu.Instance.FadeLoadScene((int)targetScene);
        }
    }
}
