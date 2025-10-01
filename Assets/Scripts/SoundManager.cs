using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{

    [SerializeField] AudioClip fuelPickup;
    [SerializeField] AudioClip coinPickup;
    [SerializeField] AudioClip crashLanding;
    [SerializeField] AudioClip landingSucces;
    [SerializeField] AudioClip thruster;

    private void Start()
    {
        Lander.Ins.OnFuelPickup += Lander_OnFuelPickup;
        Lander.Ins.OnCoinPickup += Lander_OnCoinPickup;
        Lander.Ins.OnLanded += Lander_OnLanded;
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        switch (e.type)
        {
            case Lander.LandingType.Success:
                AudioSource.PlayClipAtPoint(landingSucces, Camera.main.transform.position);
                break;
            default:
                AudioSource.PlayClipAtPoint(crashLanding, Camera.main.transform.position);
                break;
        }
    }

    private void Lander_OnCoinPickup(object sender, Lander.OnCoinPickupEventArgs e)
    {
        AudioSource.PlayClipAtPoint(coinPickup, Camera.main.transform.position);
    }

    private void Lander_OnFuelPickup(object sender, System.EventArgs e)
    {
        AudioSource.PlayClipAtPoint(fuelPickup, Camera.main.transform.position);
    }
    void PlaySound()
    {

    }
}
