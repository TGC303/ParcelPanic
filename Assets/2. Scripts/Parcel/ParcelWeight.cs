using UnityEngine;

public class ParcelWeight : MonoBehaviour
{
    public float parcelWeight;
    public int minWeight = 5;
    public int maxWeight = 250;
    
    void Start()
    {
        // Generate a random parcel weight
        parcelWeight = Random.Range(minWeight, maxWeight);
    }
}
