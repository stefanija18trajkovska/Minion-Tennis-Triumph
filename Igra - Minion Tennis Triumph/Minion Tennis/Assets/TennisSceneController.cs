using UnityEngine;
using TMPro;

public class TennisSceneController : MonoBehaviour
{
    public TMP_Text playerNameText;

    void Start()
    {
        if (PlayerPrefs.HasKey("PlayerName"))
        {
            string playerName = PlayerPrefs.GetString("PlayerName");
            playerNameText.text = playerName;
        }
    }
}
