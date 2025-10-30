using JetBrains.Annotations;
using System;
using TMPro;
using Unity.Burst.Intrinsics;
using Unity.Mathematics;
using UnityEngine;

public class LootBoxScript : MonoBehaviour
{
    //chest types and weights
    [Header("Wood Chest")]
    public int CommonW = 400;
    public int UncommonW = 250;
    public int RareW = 100;
    public int EpicW = 20;
    public int LegendaryW = 0;
    public int ChanceW = 500;
   

    [Header("Bronze Chest")]
    public int CommonB = 225;
    public int UncommonB = 350;
    public int RareB = 200;
    public int EpicB = 100;
    public int LegendaryB = 1;
    public int ChanceB = 350;

    [Header("Silver Chest")]
    public int CommonS = 200;
    public int UncommonS = 259;
    public int RareS = 300;
    public int EpicS = 100;
    public int LegendaryS = 50;
    public int ChanceS = 200;

    [Header("Gold Chest")]
    public int CommonG = 100;
    public int UncommonG = 250;
    public int RareG = 300;
    public int EpicG = 150;
    public int LegendaryG = 120;
    public int ChanceG = 100;

    [Header("Platinum Chest")]
    public int CommonP = 225;
    public int UncommonP = 350;
    public int RareP = 200;
    public int EpicP = 100;
    public int LegendaryP = 1;
    public int ChanceP = 50;

    //Display
    [Header("Displays")]
    public GameObject ChestTypeTextActive;
    public TextMeshProUGUI ChestTypeText;
    public GameObject RarityTypeTextActive;
    public TextMeshProUGUI RarityTypeText;


    public string RandomChest()
    {
        int TotalChest = ChanceW + ChanceB + ChanceS + ChanceG + ChanceP;

        int randomchestnum = UnityEngine.Random.Range(1, TotalChest);

        while (true)
        {
            if (randomchestnum >= ChanceW)
            {
                Debug.Log("Wooden");
                string randomchest = "Wooden";
                return randomchest;
            }

            if (randomchestnum >= ChanceB)
            {
                Debug.Log("Bronze");
                string randomchest = "Bronze";
                return randomchest;
            }

            if (randomchestnum >= ChanceS)
            {
                Debug.Log("Silver");
                string randomchest = "Silver";
                return randomchest;
            }

            if (randomchestnum >= ChanceG)
            {
                Debug.Log("Gold");
                string randomchest = "Gold";
                return randomchest;
            }

            if (randomchestnum >= ChanceP)
            {
                Debug.Log("Platinum");
                string randomchest = "Platinum";
                return randomchest;
            }

            else
            {
                Debug.Log("Error");
                continue;
            }
        }
        

    }



    private void Start()
    {
        ChestTypeTextActive.SetActive(false);
        RarityTypeTextActive.SetActive(false);

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            string chestType = RandomChest();
            Debug.Log("Chest: " + chestType);

            ChestTypeText.text = chestType;

            //if (Input.GetKeyDown(KeyCode.Space))
            //{

            //}
        }
    }

}
