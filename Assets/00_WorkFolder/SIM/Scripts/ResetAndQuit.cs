using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetAndQuit : MonoBehaviour
{
    public void RestartGame()
    {
        Time.timeScale = 1f;

        //AudioListener.pause = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void QuitGame()
    {
        UnityEditor.EditorApplication.isPlaying = false;

        Application.Quit();

        Debug.Log("끝끝끝"); 
    }

}
