using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitReset : MonoBehaviour
{
    [SerializeField] private string TitleSceneName;
    
    public void QuitGame()
    {
        Application.Quit();
    }

    public void ResetGame()
    {
        // 설정창이 열리면 timeScale이 0이 되므로 되돌린 뒤 이동한다
        Time.timeScale = 1f;
        SceneManager.LoadScene(TitleSceneName);
    }
}
