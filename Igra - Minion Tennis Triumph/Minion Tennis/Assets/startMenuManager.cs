using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class startMenuManager : MonoBehaviour
{
    public TMP_InputField playerNameInput;

    private string playerName;

    void Start()
    {
        // Ensure the Input Field is assigned in the Inspector
        if (playerNameInput != null)
        {
            playerNameInput.onValueChanged.AddListener(OnNameChanged);
        }
    }

    public void OnNameChanged(string name)
    {
        playerName = name;
    }

    public void StartGame()
    {
        //if (!string.IsNullOrEmpty(playerName))
        //{
          //  // Save player name to a global game manager or static variable
            //GameManager.playerName = playerName;
            //Debug.Log("Loading scene: Scenes/SampleScene");
            //SceneManager.LoadScene("Scenes/SampleScene"); // Ensure the scene name and path are correct
        //}
        //else
        //{
          //  Debug.Log("Player name is empty!");
        //}
Debug.Log("StartGame method called.");
    SceneManager.LoadScene("Scenes/SampleScene");
    }
}
