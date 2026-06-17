using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [Header("預製物件設定")]
    [SerializeField] private GameObject enemyPrefab;    // 敵人 Prefab
    [SerializeField] private Transform playerTransform; // 玩家的 Transform (用來讓敵人知道玩家在哪)

    [Header("生成時機與限制")]
    public float startSpawningAfterTime = 30f; // 遊戲進行幾秒後（後半段）才開始生怪
    public float minSpawnDelay = 5f;          // 隨機生成的最小間隔時間
    public float maxSpawnDelay = 15f;         // 隨機生成的最大間隔時間
    public int maxEnemiesInScreen = 2;        // 畫面最多殘留幾隻敵人

    private float gameTimer;
    private float nextSpawnTime;
    private List<GameObject> activeEnemies = new List<GameObject>();

    private void Start()
    {
        GameManager.Instance.onPlay.AddListener(ResetManager);
        SetNextSpawnTime();
    }

    private void Update()
    {
        if (!GameManager.Instance.isPlaying) return;

        gameTimer += Time.deltaTime;

        // 只有當遊戲時間超過指定的「後半段時間」才開始倒數生成
        if (gameTimer >= startSpawningAfterTime)
        {
            if (Time.time >= nextSpawnTime)
            {
                // 檢查目前畫面上的敵人數量是否小於上限
                if (GetActiveEnemiesCount() < maxEnemiesInScreen)
                {
                    SpawnEnemy();
                }
                SetNextSpawnTime(); // 重新計算下一次生成時間
            }
        }
    }

    private void SetNextSpawnTime()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnDelay, maxSpawnDelay);
    }

    private void SpawnEnemy()
    {
        // 隨機決定敵人的出生座標 (通常在螢幕右側上方外面，再飛進來)
        // 這裡的數值可根據你的相機大小做調整
        float spawnX = Camera.main.transform.position.x + 12f; 
        float spawnY = Random.Range(0f, 3f); 
        Vector3 spawnPos = new Vector3(spawnX, spawnY, 0f);

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        
        // 傳遞必要資訊給敵人組件
        Enemy enemyScript = newEnemy.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.Initialize(playerTransform, this);
        }

        activeEnemies.Add(newEnemy);
    }

    // 取得當前還活著的敵人數量（剔除已經死亡但還在播放掉落動畫的）
    private int GetActiveEnemiesCount()
    {
        activeEnemies.RemoveAll(item => item == null);
        int count = 0;
        foreach (var enemy in activeEnemies)
        {
            if (enemy.GetComponent<Enemy>() != null && !enemy.GetComponent<Enemy>().IsDead)
            {
                count++;
            }
        }
        return count;
    }

    private void ResetManager()
    {
        gameTimer = 0f;
        SetNextSpawnTime();
        foreach (var enemy in activeEnemies)
        {
            if (enemy != null) Destroy(enemy);
        }
        activeEnemies.Clear();
    }
}