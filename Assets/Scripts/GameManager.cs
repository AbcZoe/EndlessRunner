using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int targetFrameRate = 60;

    // Game state variables
    private int LifePoints = 10;
    [SerializeField] public int maxLifePoints = 10;
    private int currentScore = 0;
    private int shieldCount = 0;

    // Events
    public bool isPlaying = false;
    public UnityEvent onPlay = new UnityEvent();
    public UnityEvent onGameOver = new UnityEvent();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        Application.targetFrameRate = targetFrameRate;
        Application.runInBackground = true;
    }

    #region Game state management
    public void StartGame()
    {
        LifePoints = maxLifePoints;
        shieldCount = 0;
        currentScore = 0;
        Time.timeScale = 1f;
        onPlay.Invoke();
        isPlaying = true;
    }

    public void LoseLife()
    {
        LifePoints -= 1;

        if (LifePoints <= 0)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        onGameOver.Invoke();
        isPlaying = false;
        Time.timeScale = 0f;
    }
    #endregion

    #region Score management
    public void AddScore()
    {
        currentScore += 1;
    }
    #endregion

    #region Shield management
    public void CollectShield()
    {
        shieldCount += 1;
        Debug.Log("Shield collected. Total shields: " + shieldCount);
    }
    
    public void DeductShield()
    {
        if (shieldCount > 0)
        {
            shieldCount -= 1;
            Debug.Log("消耗了一個護盾。剩餘：" + shieldCount);
        }
    }
    #endregion

    #region Return values for UI
    public int PrettyCcore()
    {   
        return currentScore;
    }

    public int GetLifePoints()
    {
        return LifePoints;
    }

    public int GetShieldCount()
    {
        return shieldCount;
    }
    #endregion
}
