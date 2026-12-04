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
        // 설정창 캔버스가 페이드보다 위에 있어서 먼저 닫아야 페이드가 보인다
        if (OpenUI.Instance != null) OpenUI.Instance.Close();

        int titleIndex = FindBuildIndex(TitleSceneName);
        if (FadeManager.Instance != null && titleIndex >= 0)
            FadeManager.Instance.FadeInMoveNextScene(titleIndex);
        else
            SceneManager.LoadScene(TitleSceneName);
    }

    private static int FindBuildIndex(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            if (System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i)) == sceneName)
                return i;
        return -1;
    }
}
