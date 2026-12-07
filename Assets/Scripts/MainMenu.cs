using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public void OnPlayPressed()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    public void OnSettingsPressed()
    {
        // Placeholder for future settings
        Debug.Log("Settings clicked");
    }

    public void OnQuitPressed()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}
