using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FuelPickup : MonoBehaviour
{
    [SerializeField] float fuelAmout = 5f;

    public float FuelAmout { get => fuelAmout;  }


    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
