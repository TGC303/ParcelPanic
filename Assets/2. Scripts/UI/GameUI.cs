using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public PlayerWeight PlyerWeight;
    public TMP_Text weightText;
    public TMP_Text parcelListText;
    public TMP_Text parcelCountText;

    public string[] smallItems = 
    {
        "TV", "Microwave", "Chair", "Computer", "Dumbbells", "Purse", "Box Of Eggs"
    };

    public string[] bigItems = 
    {
        "Fridge", "Car Engine", "Safe", "Vending Machine", "Table"
    };

    
    void Update()
    {
        weightText.text = "Van Weight: " + PlyerWeight.totalWeight + " kg";
        parcelCountText.text = PlyerWeight.collectedParcels.Count + " /10";
        
        // Display individual parcels
        parcelListText.text = "Collected Parcels:\n";

        foreach (float weight in PlyerWeight.collectedParcels)
        {
            string[] items = smallItems;

            if (weight >= 120)
            {
                items = bigItems;
            }

            System.Random random = new System.Random((int)weight);
            string item = items[random.Next(items.Length)];

            parcelListText.text += item + " - " + weight + " kg\n";
        }
        
    }
}
