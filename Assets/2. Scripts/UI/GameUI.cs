using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public PlayerWeight PlyerWeight;
    public TMP_Text weightText;
    public TMP_Text parcelListText;

    void Update()
    {
        weightText.text = "Van Weight: " + PlyerWeight.totalWeight + " kg";
        
        // Display individual parcels
        parcelListText.text = "Collected Parcels:\n";

        foreach (float weight in PlyerWeight.collectedParcels)
        {
            parcelListText.text += weight + " kg\n";
        }
    }
}
