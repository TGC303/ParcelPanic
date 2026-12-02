using UnityEngine;

public class ParcelCollision : MonoBehaviour
{
    public ParcelWeight parcelKg;
    private bool collected = false;
    
    private void OnTriggerEnter(Collider other)
    {
        PlayerWeight plyWeight = other.GetComponentInParent<PlayerWeight>(); // Gets the player's Weight
        
        
        if (other.CompareTag("Player") && !collected && plyWeight.collectedParcels.Count <10 )
        {
            // Stops Player from getting two of the same parcels
            collected = true;

            other.GetComponentInParent<PlayerWeight>().AddWeight(parcelKg.parcelWeight);
            Debug.Log("Parcel collected: " + parcelKg.parcelWeight + "kg");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Sorry We are full");
        }
    }
}
