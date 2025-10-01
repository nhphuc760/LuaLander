using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPickup : MonoBehaviour
{

    [SerializeField] int price = 100;

    public int Price { get => price;  }

    public void DestroySelf()
    {
        
        Destroy(gameObject);
    }
}
