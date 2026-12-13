using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayMenuController : MonoBehaviour
{
    public void ReturnToLevels()
    {
        MainMenuController.openLevelsOnLoad = true;
        SceneManager.LoadScene("MainMenu");
    }
}
