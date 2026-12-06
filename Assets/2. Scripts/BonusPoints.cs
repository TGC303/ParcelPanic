using UnityEngine;

public class BonusPoints : MonoBehaviour
{
    public PointManager point;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && gameObject.CompareTag("BgDropOff"))
        {
            point.totalPoints += 120;
        }
        
        if (other.CompareTag("Player") && gameObject.CompareTag("SmDropOff"))
        {
            point.totalPoints += 60;
        }
    }
    
}

    
