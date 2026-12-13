using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public static bool openLevelsOnLoad;

    public GameObject levelsPanel;
    public GameObject howToPlayPanel;

    void Start()
    {
        if (openLevelsOnLoad)
        {
            openLevelsOnLoad = false;
            levelsPanel.SetActive(true);
        }
    }

    public void ShowLevels()
    {
        levelsPanel.SetActive(true);
    }

    public void HideLevels()
    {
        levelsPanel.SetActive(false);
    }

    public void ShowHowToPlay()
    {
        howToPlayPanel.SetActive(true);
    }

    public void HideHowToPlay()
    {
        howToPlayPanel.SetActive(false);
    }

    public void LoadLevel1()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void LoadLevel2()
    {
        SceneManager.LoadScene("GameplayLevel2");
    }
}
