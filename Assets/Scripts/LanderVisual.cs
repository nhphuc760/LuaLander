using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class LanderVisual : MonoBehaviour
{
    [SerializeField] ParticleSystem LeftThruster;
    [SerializeField] ParticleSystem MidThruster;
    [SerializeField] ParticleSystem RightThruster;
    [SerializeField] GameObject obj;
    //Lander lander;
    private void Awake()
    {
        //lander = GetComponent<Lander>();
        
    }


    private void Start()
    {
        Lander.Ins.OnUpForce += Lander_OnUpForce;
        Lander.Ins.OnRightForce += Lander_OnRightForce;
        Lander.Ins.OnLeftForce += Lander_OnLeftForce;
        Lander.Ins.OnBeforeForce += Lander_OnBeforeForce;
        Lander.Ins.OnLanded += Lander_OnLanded;

        SetParticleSystem(LeftThruster, false);
        SetParticleSystem(MidThruster, false);
        SetParticleSystem(RightThruster, false);
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        switch (e.type)
        {
            case Lander.LandingType.TooSteepAngle:
            case Lander.LandingType.TooFastLanding:
            case Lander.LandingType.WrongLanding:
                GameObject vfx = Instantiate(obj, transform.position, Quaternion.identity);
                Destroy(vfx, 2f);
                gameObject.SetActive(false);
                break;
        }
    }

    private void Lander_OnBeforeForce(object sender, System.EventArgs e)
    {
        SetParticleSystem(LeftThruster, false);
        SetParticleSystem(MidThruster, false);
        SetParticleSystem(RightThruster, false);
    }

    private void Lander_OnLeftForce(object sender, System.EventArgs e)
    {
        SetParticleSystem(LeftThruster, true);
       
    }

    private void Lander_OnRightForce(object sender, System.EventArgs e)
    {
     
        SetParticleSystem(RightThruster, true);
    }

    private void Lander_OnUpForce(object sender, System.EventArgs e)
    {
        SetParticleSystem(LeftThruster, true);
        SetParticleSystem(MidThruster, true);
        SetParticleSystem(RightThruster, true);
    }


    private void SetParticleSystem(ParticleSystem particle, bool enable)
    {
        ParticleSystem.EmissionModule emission = particle.emission;
        emission.enabled = enable;

    }
}
