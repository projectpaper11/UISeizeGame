using UnityEngine;

namespace _00_WorkFolder.PAP._02_Scripts.UI
{
    public class UiOpenSetting : MonoBehaviour
    {
        // 설정창(SettingSystem)은 씬을 넘어 유지되므로 정적 인스턴스로 연다
        public void Open()
        {
            if (OpenUI.Instance != null)
                OpenUI.Instance.ButtonQuit();
        }
    }
}
