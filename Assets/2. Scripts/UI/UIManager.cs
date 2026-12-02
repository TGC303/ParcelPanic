using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public void HowToPlay()
    {
        SceneManager.LoadScene("Instructions");
    }
    
    public void QuitGame()
    {
        Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }
    
    public void Play()
    {
        SceneManager.LoadScene("Demo");
    }
    
    public void Back()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
