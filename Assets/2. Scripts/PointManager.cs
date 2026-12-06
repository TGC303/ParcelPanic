using TMPro;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    public int totalPoints = 0;
    public TMP_Text pointsText;
    
    void Update()
    {
        pointsText.text = "Points: " + totalPoints;
    }
    
}


