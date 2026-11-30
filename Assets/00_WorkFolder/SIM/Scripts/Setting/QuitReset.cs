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
        SceneManager.LoadScene(TitleSceneName);
    }
}
