using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{

    public void PlayButton()
    {
        SceneManager.LoadScene("AR_Play");
    }

    public void SettingsButton()
    {
        SceneManager.LoadScene("Settings");
    }

    public void ExitButton()
    {
        Application.Quit();
    }
}
