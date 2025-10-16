using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    public void StartTennisGame()
    {
        SceneManager.LoadScene("Tennis");
    }
}
