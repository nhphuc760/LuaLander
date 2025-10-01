using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{

    private void Awake()
    {
        GameManager.ResetStaticData();
    }
    public void PlayBTN()
    {
       
        SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
    }
    public void QuitBTN()
    {
        Application.Quit();
    }
}
