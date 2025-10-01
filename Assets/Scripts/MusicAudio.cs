using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MusicAudio : MonoBehaviour
{
    AudioSource musicAuSource;
    static float time;
    private void Awake()
    {
       
      musicAuSource = GetComponent<AudioSource>();

        musicAuSource.time = time;
    }

    private void Start()
    {
      
    }

    private void Update()
    {
        time = musicAuSource.time;
    }

}
