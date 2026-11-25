using System.Collections.Generic;
using UnityEngine;

public class ex12 : MonoBehaviour
{

    public Dictionary<string, int> Prices = new Dictionary<string, int>()
    {
        {"Sword", 120},
        {"Shield", 80},
        {"Potion", 120},
        {"Map", 15}
    };
    public int PlayerGold = 100;
    public void BuyItem(string item)
    {
        if (!Prices.ContainsKey(item))
        {
            Debug.LogFormat("{0} is not sold here.", item);
        }
        else if (PlayerGold >= Prices[item])
        {
            PlayerGold -= Prices[item];
            Debug.LogFormat("Bought {0}. Gold left: {1}", item, PlayerGold);
        }
        else
        {
            Debug.LogFormat("Not enough gold for {0}.", item);
        }
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Debug.Log("Sword Price: " + Prices["Sword"]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
