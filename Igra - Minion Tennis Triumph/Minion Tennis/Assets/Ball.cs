using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Ball : MonoBehaviour
{
    public CanvasManager canvasManager;

    // References to canvas elements for Set 1
    public Image set1PlayerImage;
    public Image set1BotImage;
    public TMP_Text set1PlayerScoreText;
    public TMP_Text set1BotScoreText;

    // References to canvas elements for Set 2
    public Image set2PlayerImage;
    public Image set2BotImage;
    public TMP_Text set2PlayerScoreText;
    public TMP_Text set2BotScoreText;

    // References to canvas elements for Set 3
    public Image set3PlayerImage;
    public Image set3BotImage;
    public TMP_Text set3PlayerScoreText;
    public TMP_Text set3BotScoreText;
    
    private int playerScoreSet1;
    private int botScoreSet1;
    private int playerScoreSet2;
    private int botScoreSet2;
    private int playerScoreSet3;
    private int botScoreSet3;

    private int currentSet = 1;
     private int playerSetsWon; // Track the number of sets won by the player
    private int botSetsWon;    // Track the number of sets won by the bot

    Vector3 initialPos; // ball's initial position
    public string hitter;

    int playerScore;
    int botScore;

    public bool playing = true;
    
    private void DetermineWinner(int playerScore, int botScore, Image playerImage, Image botImage)
{
    if (playerScore > botScore)
    {
        playerImage.gameObject.SetActive(true); // Display player image for the current set
        playerScore = 0;
        playerSetsWon++; // Increment player sets won
    }
    else if (botScore > playerScore)
    {
        botImage.gameObject.SetActive(true); // Display bot image for the current set
        botScore = 0;
        botSetsWon++; // Increment bot sets won
    }

    if (currentSet == 3)
    {
        if (playerSetsWon > botSetsWon)
        {
            // If the player has won more sets, load the "Win" scene
            SceneManager.LoadScene("Win");
        }
        else
        {
            // If the bot has won more sets, load the "Loss" scene
            SceneManager.LoadScene("Loss");
        }
    }
}

    private void HandleSetScore(ref int playerScore,ref int botScore, TMP_Text playerScoreText, TMP_Text botScoreText, Image playerImage, Image botImage)
    {
        if (hitter == "player")
        {
            playerScore++;
            playerScoreText.text = playerScore.ToString();
        }
        else if (hitter == "bot")
        {
            botScore++;
            botScoreText.text = botScore.ToString();
        }

        if (playerScore == 5 || botScore == 5)
        {
            DetermineWinner(playerScore, botScore, playerImage, botImage);

            // Reset scores for the next set
            playerScore = 0;
            botScore=0;

            

            // Move to the next set
            currentSet++;

            // Reset playing flag for the next set
            playing = true;
        }
    }

    private void HandleSetScoree(ref int playerScore, ref int botScore, TMP_Text playerScoreText, TMP_Text botScoreText, Image playerImage, Image botImage)
    {
        if (hitter == "player")
        {
            botScore++;
            botScoreText.text = botScore.ToString();
        }
        else if (hitter == "bot")
        {
            playerScore++;
            playerScoreText.text = playerScore.ToString();
        }

        if (playerScore == 5 || botScore == 5)
        {
            DetermineWinner(playerScore, botScore, playerImage, botImage);

            // Reset scores for the next set
            

            

            // Move to the next set
            currentSet++;

            // Reset playing flag for the next set
            playing = true;
        }
    }


    private void Start()
    {
        canvasManager.StartON();
        initialPos = transform.position; // default it to where we first place it in the scene
        playerScore = 0;
        botScore = 0;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Wall")) // if the ball hits a wall
        {
            GetComponent<Rigidbody>().velocity = Vector3.zero; // reset it's velocity to 0 so it doesn't move anymore
            GetComponent<Rigidbody>().angularVelocity = Vector3.zero; // reset it's velocity to 0 so it doesn't move anymore
            transform.position = initialPos; // reset it's position 

            GameObject.Find("player").GetComponent<Player>().Reset();
            switch (currentSet)
            {
                case 1:
                    HandleSetScore(ref playerScoreSet1,ref botScoreSet1, set1PlayerScoreText, set1BotScoreText, set1PlayerImage, set1BotImage);
                    break;
                case 2:
                    HandleSetScore(ref playerScoreSet2,ref botScoreSet2, set2PlayerScoreText, set2BotScoreText, set2PlayerImage, set2BotImage);
                    break;
                case 3:
                    HandleSetScore(ref playerScoreSet3,ref botScoreSet3, set3PlayerScoreText, set3BotScoreText, set3PlayerImage, set3BotImage);
                    break;
            }

                      transform.position = initialPos;

        
        }
        

         else if (collision.transform.CompareTag("Net")) // if the ball hits a wall
        {
            GetComponent<Rigidbody>().velocity = Vector3.zero; // reset it's velocity to 0 so it doesn't move anymore
            GetComponent<Rigidbody>().angularVelocity = Vector3.zero; // reset it's velocity to 0 so it doesn't move anymore
            

            GameObject.Find("player").GetComponent<Player>().Reset();
            switch (currentSet)
            {
                case 1:
                    HandleSetScoree(ref playerScoreSet1,ref botScoreSet1, set1PlayerScoreText, set1BotScoreText, set1PlayerImage, set1BotImage);
                    break;
                case 2:
                    HandleSetScoree(ref playerScoreSet2, ref botScoreSet2, set2PlayerScoreText, set2BotScoreText, set2PlayerImage, set2BotImage);
                    break;
                case 3:
                    HandleSetScoree(ref playerScoreSet3,ref botScoreSet3, set3PlayerScoreText, set3BotScoreText, set3PlayerImage, set3BotImage);
                    break;
            }
                       transform.position = initialPos;


                  
        }

    }


    private void OnTriggerEnter(Collider other){
         if(other.CompareTag("Out") && playing){
         switch (currentSet)
            {
                case 1:
                    HandleSetScoree(ref playerScoreSet1,ref botScoreSet1, set1PlayerScoreText, set1BotScoreText, set1PlayerImage, set1BotImage);
                    break;
                case 2:
                    HandleSetScoree(ref playerScoreSet2,ref botScoreSet2, set2PlayerScoreText, set2BotScoreText, set2PlayerImage, set2BotImage);
                    break;
                case 3:
                    HandleSetScoree(ref playerScoreSet3,ref botScoreSet3, set3PlayerScoreText, set3BotScoreText, set3PlayerImage, set3BotImage);
                    break;
            }
                         transform.position = initialPos;
       


        }               
         

    }

}