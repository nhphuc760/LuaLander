using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LanderUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI stateText;
    [SerializeField] TextMeshProUGUI nextButtonText;
    [SerializeField] Button NextBTN;
    bool isTimerActive;
    float time;
    Action OnClickNextButton;
    private void Awake()
    {
        NextBTN.onClick.AddListener(() => {
            OnClickNextButton();
        });
    }
    private void Start()
    {
        Lander.Ins.OnLanded += Lander_OnLanded;
        Lander.Ins.OnStateChanged += Lander_OnStateChanged;
        Hide();
    }

    private void Lander_OnStateChanged(object sender, Lander.OnStateChangedEventArgs e)
    {
       isTimerActive = e.State == Lander.State.Normal;
       
    }
    private void Update()
    {
        if(isTimerActive)
        {
            time += Time.deltaTime;
        }
    }

    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        
        if(e.type == Lander.LandingType.Success)
        {
            nextButtonText.text = "CONTINUE";
            titleText.text = "SUCCESSFULL";
            OnClickNextButton = GameManager.Ins.GoToNextLevel;
        }
        else
        {
            nextButtonText.text = "RETRY";
            OnClickNextButton = GameManager.Ins.RetryThisLevel;
            titleText.text = "<color=red>CRASH!</color>";
        }
           
        stateText.text =Mathf.RoundToInt(e.landingSpeed * 10f) + "\n" 
            + Mathf.Round(e.dotVector * 100f) + "\n" 
            + e.scoreMultiplier + "\n" 
            + e.score;
        Show();
    }

    void Show()
    {
        gameObject.SetActive(true);
    }
    void Hide()
    {
        gameObject.SetActive(false);
    }
}
