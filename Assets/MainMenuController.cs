using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject mainMenuPanel;
    public GameObject gameplay;

    void Start()
    {
        mainMenuPanel.SetActive(true);    // Show main menu
        gameplay.SetActive(false);        // Hide gameplay
        settingsPanel.SetActive(false);   // Hide settings
    }

    public void StartGame()
    {
        mainMenuPanel.SetActive(false); // Hide menu
        gameplay.SetActive(true);       // Start the actual game
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game Closed"); // Only visible in the Editor
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
