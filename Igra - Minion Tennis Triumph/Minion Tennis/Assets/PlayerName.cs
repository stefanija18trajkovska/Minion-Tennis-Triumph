using UnityEngine;
using TMPro;

public class Tennis : MonoBehaviour
{
    public TMP_Text playerNameText;

    void Start()
    {
        string playerName = PlayerPrefs.GetString("PlayerName", "Default Name");
        playerNameText.text = playerName;
    }
}
