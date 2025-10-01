using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [SerializeField] Button resumeBTN;
   
    private void Awake()
    {
        if(resumeBTN != null)
        {
            resumeBTN.onClick.AddListener(GameManager.Ins.UnPauseGame);
           
        }
        
    }

    private void Start()
    {
        GameManager.Ins.OnGameUnPaused += GameManager_OnGameUnPaused;
        GameManager.Ins.OnGamePaused += GameManager_OnGamePaused;
        Hide();
    }

    private void GameManager_OnGamePaused(object sender, EventArgs e)
    {
        Show();
    }

    private void GameManager_OnGameUnPaused(object sender, EventArgs e)
    {
        Hide();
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
