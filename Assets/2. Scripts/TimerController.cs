using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerController : MonoBehaviour
{
    // Inspiration: https://youtu.be/T0atxxGoOlE?si=Xd8liyZoomJG7Edk
    
    public float StarTime = 3000f;
    private float TimeLeft;
    public TMP_Text TimerText;

    void Start()
    {
        TimeLeft = StarTime;
    }

    void Update()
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