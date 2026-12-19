using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("DemoScene");
    }

    public void PlayMap2()
    {
        SceneManager.LoadScene("Map 2");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
