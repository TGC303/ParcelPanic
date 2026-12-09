using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerController : MonoBehaviour
{
    // Inspiration: https://youtu.be/T0atxxGoOlE?si=Xd8liyZoomJG7Edk
    
    public float StarTime = 3000f;
    private float TimeLeft;
    public TMP_Text TimerText;
    public float countdown = 5f;
    public PlayerMovement playerMovement;

    void Start()
    {
        TimeLeft = StarTime;
        // Stop the player from moving
        playerMovement.enabled = false;
    }
    
    void Update()
    {
        if (countdown > 0)
        {
            StartingCountdown();
        }
        else
        {
            playerMovement.enabled = true;
            GameTimer();
        }
    }

    // 5 sec starting countdown
    void StartingCountdown()
    {
        countdown -= Time.deltaTime;
        TimerText.text = countdown.ToString("0");
    }

    // 3min game timer
    void GameTimer()
    {
        if (TimeLeft > 0)
        {
            TimeLeft -= Time.deltaTime;
        }
        else if (TimeLeft <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }

        TimeLeft = Mathf.Max(0, TimeLeft);

        int minutes = Mathf.CeilToInt(TimeLeft) / 60;
        int seconds = Mathf.CeilToInt(TimeLeft) % 60;

        TimerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}
    