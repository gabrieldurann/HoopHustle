using UnityEngine;
using UnityEngine.SceneManagement;

// The buttons on the main menu.
public class MainMenu : MonoBehaviour
{
    public GameObject howToPlayPanel;

    void Start()
    {
        howToPlayPanel.SetActive(false);
        Music.instance.PlayMusic(false);

        // A game can't close a browser tab, so hide the quit button on the web
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            GameObject.Find("Button QUIT").SetActive(false);
        }
    }

    public void Play()
    {
        GameManager.currentLevel = 0;
        SceneManager.LoadScene("Game");
    }

    public void ShowHowToPlay()
    {
        howToPlayPanel.SetActive(true);
    }

    public void HideHowToPlay()
    {
        howToPlayPanel.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
