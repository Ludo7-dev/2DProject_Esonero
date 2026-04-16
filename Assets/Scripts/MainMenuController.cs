using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject mainPanel;

    void Start()
    {
        CloseSettings(); // Assicurati che parta con il menu principale
    }

    public void PlayGame()
    {
        
        SceneManager.LoadScene("Scena_1");
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Uscita dal gioco!");
        Application.Quit();
    }
}