using UnityEngine;
using UnityEngine.UI;

public class PanelAudioController : MonoBehaviour
{
    public GameObject pausePanel; // Reference to the panel that appears when the pause button is pressed
    public AudioSource audioSource; // Reference to the AudioSource component

    void Update()
    {
        // Check if the pause panel is active
        bool isPausePanelActive = pausePanel.activeSelf;

        // Check if the audio source is playing and the pause panel is not active
        if (audioSource.isPlaying && !isPausePanelActive)
        {
            audioSource.Pause(); // Pause the audio playback
        }
        // Check if the audio source is not playing and the pause panel is active
        else if (!audioSource.isPlaying && isPausePanelActive)
        {
            audioSource.Play(); // Start playing the audio
        }
    }
}
