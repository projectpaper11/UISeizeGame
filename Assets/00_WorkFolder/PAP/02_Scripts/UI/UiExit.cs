using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class UiExit : MonoBehaviour
    {
        public void Exit()
        {
            Seize.Audio.SeizeAudio.Instance?.PlayUiClick();
            Application.Quit();
        }
    }
}
