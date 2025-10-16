using UnityEngine;
using UnityEngine.UI;
using TMPro;
 


public class CanvasManager : MonoBehaviour
{
    public Image set1PlayerImage;
    public Image set1BotImage;
    public Image set2PlayerImage;
    public Image set2BotImage;
    public Image set3PlayerImage;
    public Image set3BotImage;
    public TMP_Text set1PlayerScoreText;
    public TMP_Text set1BotScoreText;
    public TMP_Text set2PlayerScoreText;
    public TMP_Text set2BotScoreText;
    public TMP_Text set3PlayerScoreText;
    public TMP_Text set3BotScoreText;


    public void StartON()
    {
        // Hide all images at the beginning of the game
        set1PlayerImage.gameObject.SetActive(false);
        set1BotImage.gameObject.SetActive(false);
        set2PlayerImage.gameObject.SetActive(false);
        set2BotImage.gameObject.SetActive(false);
        set3PlayerImage.gameObject.SetActive(false);
        set3BotImage.gameObject.SetActive(false);
        // Hide images for other sets as needed...
    }
}
