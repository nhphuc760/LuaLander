using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cinemachine;
using UnityEditor.AddressableAssets.Build;
using UnityEngine;
using UnityEngine.AddressableAssets;
public class GameManager : MonoBehaviour
{
    public static GameManager Ins { get; private set; }
    
    static int levelNumber = 1;
    static int totalScore = 0;
    
    public static void ResetStaticData()
    {
        levelNumber = 1;
        totalScore = 0;
    }


    //[SerializeField] List<GameLevel> gameLevels;
    [SerializeField] CinemachineVirtualCamera virtualCamera;
    [SerializeField] AssetReference[] levels;
    GameObject currentLevel;
 

    float time;
    int score;
    

    public int Score { get => score;  }
    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnPaused;

    private void Awake()
    {
        if(Ins == null)
        {
            Ins = this;
        }
        else
        {
            Destroy(gameObject);
        }
            
    }
    private async void Start()
    {
        score = 0;
        Lander.Ins.OnCoinPickup += Ins_OnCoinPickup;
        Lander.Ins.OnLanded += Ins_OnLanded;
        Lander.Ins.OnStateChanged += Ins_OnStateChanged;
        GameInput.Ins.OnPauseGame += Ins_OnPauseGame;
        await LoadCurrentLevel();
    }

    

    

    private void Update()
    {
        time += Time.deltaTime;
    }
  

   
    void AddScore(int score)
    {
        this.score += score;
    }
    public float GetTime()
    {
        return time;
    }
    async Task LoadCurrentLevel()
    {
        GameLevel level = await GetGameLevel();   
        if(level == null)
        {
            Debug.LogError("No level found for level number " + levelNumber);
            return;
        }
        Lander.Ins.transform.position = level.GetStartPosition();
        virtualCamera.Follow = level.GetCameraTargetTransform();
        CinemachineZoom2D.Ins.SetTargetOrthographicSize(level.GetZoomOrthographicSize());
    }

    async Task<GameLevel> GetGameLevel()
    {
        //foreach (GameLevel level in gameLevels)
        //{
        //    if (levelNumber == level.GetLevelNumber())
        //    {
        //        return level;
        //    }
        //}
        if(levelNumber > levels.Length)
        {
            return null;
        }
        currentLevel = await Addressables.InstantiateAsync(levels[levelNumber - 1], Vector3.zero, Quaternion.identity).Task;
        return currentLevel.GetComponent<GameLevel>();
    }

    public async void GoToNextLevel()
    {
        levelNumber++;
        totalScore += score;
        Addressables.ReleaseInstance(currentLevel);
        GameLevel level = await GetGameLevel();
        if (level == null)
        {
            SceneLoader.LoadScene(SceneLoader.Scene.GameOverScene);
        }else
            SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
    }

    public void RetryThisLevel()
    {
        SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
    }
    public int GetLevel()
    {
        return levelNumber;
    }
    public void PauseGame()
    {
        Time.timeScale = 0f;
        OnGamePaused?.Invoke(this, EventArgs.Empty);
    }
    public void UnPauseGame()
    {
        Time.timeScale = 1f;
        OnGameUnPaused?.Invoke(this, EventArgs.Empty);
    }

    public static int GetTotalScore()
    {
        return totalScore;
    }


    private void Ins_OnPauseGame(object sender, EventArgs e)
    {
        PauseGame();
    }

    private void Ins_OnStateChanged(object sender, Lander.OnStateChangedEventArgs e)
    {
        if (e.State == Lander.State.Normal)
        {
            virtualCamera.Follow = Lander.Ins.transform;
            CinemachineZoom2D.Ins.SetNormalOrthographicSize();
        }
    }
    private void Ins_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        AddScore(e.score);
    }
    private void Ins_OnCoinPickup(object sender, Lander.OnCoinPickupEventArgs e)
    {
        AddScore(e.price);
    }
}
