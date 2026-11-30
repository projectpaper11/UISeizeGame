using _00_WorkFolder.PAP._02_Scripts.MainSystems;
using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts
{
    public class ToMainMenu : MonoBehaviour
    {
        public void ReturnToMenu()
        {
            MainMenu.Instance.FadeLoadScene((int)SceneIndex.MainMenu);
        }
    }
}
