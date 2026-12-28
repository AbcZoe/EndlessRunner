using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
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
        // 初始化單例模式
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        Application.targetFrameRate = targetFrameRate;
        Application.runInBackground = true;
    }

    #region Game state management
    public void StartGame()
    {
        EnemyBullet[] bullets = FindObjectsByType<EnemyBullet>(FindObjectsSortMode.None);

        foreach (EnemyBullet bullet in bullets)
        {
            Destroy(bullet.gameObject);
        }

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

    public void Pause()
    {
        SetHighestScore();
        Time.timeScale = 0f;
        isPlaying = false;
    }

    public void BackToGame()
    {
        isPlaying = true;
        Time.timeScale = 1f;
    }

    private void SetHighestScore()
    {
        // 如果目前分數大於歷史最高分數
        if (currentScore > PlayerPrefs.GetInt("HighestScore"))
        {
            // 更新最高分數
            PlayerPrefs.SetInt("HighestScore", currentScore);

            // 記憶體寫入硬碟（確保資料有成功儲存）
            PlayerPrefs.Save();

            Debug.Log("新紀錄！最高分數已更新為: " + currentScore);
        }
    }

    private void GameOver()
    {
        onGameOver.Invoke();
        SetHighestScore();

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
