using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pauseMenu : MonoBehaviour
{
    [SerializeField] GameObject PauseMenu;
    [SerializeField] GameObject Pausee;
    
    public void Pause(){
          PauseMenu.SetActive(true);
           
          Time.timeScale = 0;}

    public void Resume(){
          PauseMenu.SetActive(false);
          
          Time.timeScale = 1;}
   
    public void Restart(){
          SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
          
          Time.timeScale = 1;}
    
    public void Home(){
          SceneManager.LoadScene("MainMenu");
          
          Time.timeScale = 1;}
          
 public void Quit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Stops play mode in the editor
        #else
            Application.Quit(); // Quits the application in a standalone build
        #endif
    }







 }
