using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    public TMP_InputField nameInputField;

    public void OnStartGameButtonPressed()
    {
        string playerName = nameInputField.text;
        PlayerPrefs.SetString("PlayerName", playerName);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Tennis");
    }
}
