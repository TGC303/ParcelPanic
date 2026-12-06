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

        parcelListText.text = "Collected Parcels:\n";

        foreach (float weight in PlyerWeight.collectedParcels)
        {
            string[] items = smallItems;
            string colour = "#00517f"; // Blue Text

            if (weight >= 120)
            {
                items = bigItems;
                colour = "#E69F00"; // Orange text
            }

            System.Random random = new System.Random((int)weight);
            string item = items[random.Next(items.Length)];

            // Apply colour to text
            parcelListText.text += "<color=" + colour + ">"  + item + " - " + weight + " kg</color>\n";
        }
    }
}