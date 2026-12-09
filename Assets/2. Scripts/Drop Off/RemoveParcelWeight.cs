using System.Collections.Generic;
using UnityEngine;

public class RemoveParcelWeight : MonoBehaviour
{
    public PlayerWeight plyWeight;
    public PlayerMovement plymove;
    public AudioSource audioSource;
    public PointManager point;
    
    public void SmallRemoveWeight(SmallDropOff smdropOff)
    {
        //finds parcels between 5kg and 125kg
        List<float> availableParcels = plyWeight.collectedParcels.FindAll(weight => weight >= 5 && weight <= 125);

        if (availableParcels.Count > 0)
        {
            // Randomly select a collected parcel
            float weight = availableParcels[Random.Range(0, availableParcels.Count)];
            plyWeight.collectedParcels.Remove(weight);
            plyWeight.totalWeight -= weight;
            plymove.MoveSpeed += weight * 0.005f;
            plymove.MaxSpeed += weight * 0.005f;
            smdropOff.Small_DropOff();
            point.totalPoints += 50;
            audioSource.Play();
            Debug.Log("Parcel delivered: " + weight + "kg");
            Debug.Log("Total weight: " + plyWeight.totalWeight + "kg");
        }
        else
        {
            Debug.Log("No suitable parcels to deliver");
        }
    }

    public void BigRemoveWeight(BigDropOff bgdropOff)
    {
        //finds parcels between 126g and 250g
        List<float> availableParcels = plyWeight.collectedParcels.FindAll(weight => weight >= 126 && weight <= 250);

        if (availableParcels.Count > 0)
        {
            // Randomly select a collected parcel
            float weight = availableParcels[Random.Range(0, availableParcels.Count)];
            plyWeight.collectedParcels.Remove(weight);
            plyWeight.totalWeight -= weight;
            plymove.MoveSpeed += weight * 0.05f;
            plymove.MaxSpeed += weight * 0.05f;
            bgdropOff.Big_DropOff();
            point.totalPoints += 100;
            audioSource.Play();
            Debug.Log("Parcel delivered: " + weight + "kg");
            Debug.Log("Total weight: " + plyWeight.totalWeight + "kg");
        }
        else
        {
            Debug.Log("No suitable parcels to deliver");
        }
    }
}
