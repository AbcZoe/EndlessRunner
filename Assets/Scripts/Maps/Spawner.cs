using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("地圖區塊設定")]
    [Tooltip("請拖入純平地、沒有任何障礙物的安全區塊 Prefab")]
    [SerializeField] private GameObject safeStartSegmentPrefab; // 【新增】專門放第一塊的安全平地
    
    [Tooltip("請拖入其他包含障礙物、坑洞的隨機挑戰區塊 Prefabs")]
    [SerializeField] private GameObject[] challengeSegmentPrefabs; // 原本的隨機挑戰區塊陣列
    
    [Header("衝刺道具設定")]
    [Tooltip("加速倍率")]
    [SerializeField] private float boostSpeedMultiplier = 2.5f; // 吃到道具後的加速倍率
    private bool isBoosting = false; // 目前是否處於衝刺加速狀態   

    [Header("基礎數值 (初始值)")]
    [SerializeField] private int initialSegmentsCount = 5;    
    [SerializeField] private float segmentLength = 20f;    
    public float scrollSpeed = 5f;         
    [Range(0, 1)] public float speedFactor = 0.2f; 

    [Header("運行時實際數值")]
    public float _currentScrollSpeed;      
    private float timeAlive;               
    private Vector3 nextSpawnPosition;     
    private List<GameObject> activeSegments = new List<GameObject>(); 

    private void Start()
    {
        // 遊戲一啟動，讓玩家有地方站
        InitializeFirstMap();

        // 監聽遊戲正式開始事件
        GameManager.Instance.onPlay.AddListener(ResetSpawner);
    }

    private void Update()
    {
        // 只有當遊戲真正開始進行時，地圖才會開始移動
        if (GameManager.Instance.isPlaying)
        {
            timeAlive += Time.deltaTime;

            CalculateSpeed();

            MoveSegments();

            CheckAndLifecycleSegments();
        }
    }

    #region 速度與移動計算
    private void CalculateSpeed()
    {
        float baseSpeed = scrollSpeed * Mathf.Pow(timeAlive, speedFactor);

        // 如果正在衝刺，就把基礎速度乘上倍率；否則保持原樣
        if (isBoosting)
        {
            _currentScrollSpeed = baseSpeed * boostSpeedMultiplier;
        }
        else
        {
            _currentScrollSpeed = baseSpeed;
        }
    }
    
    private void MoveSegments()
    {
        foreach (GameObject segment in activeSegments)
        {
            segment.transform.Translate(Vector3.left * _currentScrollSpeed * Time.deltaTime);
        }
        
        nextSpawnPosition += Vector3.left * _currentScrollSpeed * Time.deltaTime;
    }
    #endregion

    #region 生成與回收地圖區塊
    private void InitializeFirstMap()
    {
        // 從 Spawner 的位置開始往右鋪路
        nextSpawnPosition = transform.position;

        for (int i = 0; i < initialSegmentsCount; i++)
        {
            // 【核心邏輯修改】
            if (i == 0)
            {
                // 當 i == 0 時，強行生成安全平地
                SpawnSafeSegment();
            }
            else
            {
                // 後面的區塊才走隨機挑戰區塊
                SpawnRandomChallengeSegment();
            }
        }
    }

    /// 生成專屬的安全平地
    private void SpawnSafeSegment()
    {
        if (safeStartSegmentPrefab == null)
        {
            Debug.LogError("尚未指派 Safe Start Segment Prefab！");
            return;
        }

        GameObject spawnedSegment = Instantiate(safeStartSegmentPrefab, nextSpawnPosition, Quaternion.identity);
        activeSegments.Add(spawnedSegment);

        // 前進到下一個生成點
        nextSpawnPosition += new Vector3(segmentLength, 0, 0);
    }

    /// 隨機抽取挑戰區塊生成
    private void SpawnRandomChallengeSegment()
    {
        if (challengeSegmentPrefabs.Length == 0) return;

        GameObject segmentToSpawn = challengeSegmentPrefabs[UnityEngine.Random.Range(0, challengeSegmentPrefabs.Length)];
        GameObject spawnedSegment = Instantiate(segmentToSpawn, nextSpawnPosition, Quaternion.identity);
        activeSegments.Add(spawnedSegment);

        // 前進到下一個生成點
        nextSpawnPosition += new Vector3(segmentLength, 0, 0);
    }

    // 補上區塊
    private void CheckAndLifecycleSegments()
    {
        // 當第一塊的區塊完全移出左邊螢幕外，就把它刪掉，並在後面補上一個新的挑戰區塊
        if (activeSegments.Count > 0 && activeSegments[0].transform.position.x < transform.position.x - segmentLength)
        {
            GameObject oldSegment = activeSegments[0];
            activeSegments.RemoveAt(0);
            Destroy(oldSegment);

            // 遊戲進行中補上的新地圖，必須是有障礙物的挑戰地圖
            SpawnRandomChallengeSegment();
        }
    }

    private void ResetSpawner()
    {
        timeAlive = 1f;
        _currentScrollSpeed = scrollSpeed;

        ClearAllSegments();
        InitializeFirstMap();
    }

    //  清空現有區塊（重新開始遊戲時)
    private void ClearAllSegments()
    {
        foreach (GameObject segment in activeSegments)
        {
            Destroy(segment);
        }
        activeSegments.Clear();
    }
    #endregion
    
    #region 衝刺加速相關
    public void StartBoostSpeed()
    {
        isBoosting = true;
    }

    public void EndBoostSpeed()
    {
        isBoosting = false;
    }
    #endregion
    
}