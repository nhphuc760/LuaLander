using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI finalScoreText;
    [SerializeField] Button mainMenuBTN;
    private void Awake()
    {
        if(mainMenuBTN != null)
        {
            mainMenuBTN.onClick.AddListener(LoadMenuScene);
        }
    }
    private void Start()
    {
        if(finalScoreText != null)
        {
            finalScoreText.text = "FianlScore: " + GameManager.GetTotalScore().ToString();
        }
    }


    void LoadMenuScene()
    {
        SceneLoader.LoadScene(SceneLoader.Scene.MenuScene);
    }
}
