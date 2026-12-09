using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public PlayerMovement player;
    
    void Update()
    {
        if (player.transform.position.y < -8f)
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}
