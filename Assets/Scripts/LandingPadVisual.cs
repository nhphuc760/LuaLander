using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LandingPadVisual : MonoBehaviour
{
    [SerializeField] TextMeshPro scoreMultiplierText;
    LandingPad landingPad;
    private void Awake()
    {
        landingPad = GetComponent<LandingPad>();         
        
    }
    private void Start()
    {
        if(scoreMultiplierText != null)
        {
            scoreMultiplierText.text = "x" + landingPad.ScoreMultiplier.ToString();
        }
    }
}
