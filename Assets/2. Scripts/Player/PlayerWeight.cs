using System.Collections.Generic;
using UnityEngine;

public class PlayerWeight : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public List<float> collectedParcels = new List<float>();
    public float totalWeight = 0f;

    public void AddWeight(float weight)
    {
        collectedParcels.Add(weight);
        totalWeight += weight;
        if (weight <= 25)
        {
            // Light parcel
            playerMovement.MoveSpeed -= weight * 0.05f;
            playerMovement.MaxSpeed -= weight * 0.05f;
        }
        else
        {
            // Heavy parcel
            playerMovement.MoveSpeed -= weight * 0.5f;
            playerMovement.MaxSpeed -= weight * 0.5f;
        }
        // Minimum speed limits
        playerMovement.MoveSpeed = Mathf.Max(100f, playerMovement.MoveSpeed);
        playerMovement.MaxSpeed = Mathf.Max(100f, playerMovement.MaxSpeed);
        
        Debug.Log("Total weight: " + totalWeight + "kg");
    }
}