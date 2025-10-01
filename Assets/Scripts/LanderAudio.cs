using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanderAudio : MonoBehaviour
{
    [SerializeField] AudioSource landerAudio;
    Lander lander;
    private void Awake()
    {
        lander = GetComponent<Lander>();
    }
    private void Start()
    {
        
        lander.OnBeforeForce += Lander_OnBeforeForce;
        lander.OnUpForce += Lander_OnUpForce;
        lander.OnLeftForce += Lander_OnLeftForce;
        lander.OnRightForce += Lander_OnRightForce;
        landerAudio.Pause();
    }

    private void Lander_OnRightForce(object sender, System.EventArgs e)
    {
        if(!landerAudio.isPlaying) 
        landerAudio.Play();
    }

    private void Lander_OnLeftForce(object sender, System.EventArgs e)
    {
        if (!landerAudio.isPlaying)
            landerAudio.Play();
    }

    private void Lander_OnUpForce(object sender, System.EventArgs e)
    {
        if (!landerAudio.isPlaying)
            landerAudio.Play();
    }

    private void Lander_OnBeforeForce(object sender, System.EventArgs e)
    {
            landerAudio.Pause();
    }
}
