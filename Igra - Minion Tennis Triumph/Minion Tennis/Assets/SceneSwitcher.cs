using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void SwitchToStartMenu()
    {
        SceneManager.LoadScene("StartMenu");
    }
}
