using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LossController : MonoBehaviour
{
    public void Quit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Stops play mode in the editor
        #else
            Application.Quit(); // Quits the application in a standalone build
        #endif
    }

     public void Home(){
          SceneManager.LoadScene("MainMenu");
          
          Time.timeScale = 1;}
}
