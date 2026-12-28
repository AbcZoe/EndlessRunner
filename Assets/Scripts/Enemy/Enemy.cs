using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // 如果你使用 TextMeshPro 顯示點擊次數

public class Enemy : MonoBehaviour
{
    [Header("血量與UI")]
    public int maxClicksToDefeat = 3;   // 需要點擊幾次才能擊敗
    [SerializeField] private TextMeshProUGUI hpText; // 拖入敵人身上的 TMP 文字元件

    [Header("盤旋移動設定")]
    public float moveSpeed = 3f;
    public float hoverRangeX = 2f;      // 左右盤旋的範圍
    public float hoverRangeY = 0.5f;    // 上下漂浮的範圍
    public float targetDistanceToPlayerX = 5f; // 與玩家保持的 X 軸距離

    [Header("攻擊設定")]
    [SerializeField] private GameObject bulletPrefab; // 子彈的 Prefab
    public float minAttackInterval = 2f;
    public float maxAttackInterval = 5f;

    private int currentHp;
    private Transform player;
    private EnemyManager manager;
    private Vector3 hoverCenterPos;
    private float randomSeedX;
    private float randomSeedY;
    private bool isDead = false;

    public bool IsDead => isDead;

    public void Initialize(Transform playerTransform, EnemyManager enemyManager)
    {
        player = playerTransform;
        manager = enemyManager;
        currentHp = maxClicksToDefeat;
        UpdateHPUI();

        // 讓每隻敵人的飄動頻率隨機，看起來比較生動
        randomSeedX = Random.Range(0f, 100f);
        randomSeedY = Random.Range(0f, 100f);

        // 設定起初的盤旋中心點 (在玩家前上方)
        hoverCenterPos = transform.position;

        // 開始攻擊排程
        StartCoroutine(AttackRoutine());
    }

    private void Update()
    {
        if (isDead || player == null || !GameManager.Instance.isPlaying) return;

        // 1. 動態更新盤旋中心（讓中心點跟著玩家的 X 軸移動，維持在前上方）
        float targetX = player.position.x + targetDistanceToPlayerX;
        hoverCenterPos.x = Mathf.MoveTowards(hoverCenterPos.x, targetX, moveSpeed * Time.deltaTime);
        // Y 軸維持出生時的高度
        
        // 2. 使用正弦波 (Mathf.Sin) 模擬在範圍內上下左右盤旋漂浮
        float offsetX = Mathf.Sin(Time.time * 2f + randomSeedX) * hoverRangeX;
        float offsetY = Mathf.Sin(Time.time * 3f + randomSeedY) * hoverRangeY;

        transform.position = hoverCenterPos + new Vector3(offsetX, offsetY, 0f);

        // 點擊判斷，支援電腦滑鼠 + 手機多點觸控
        CheckHitInput();
    }
    
    private void CheckHitInput()
    {
        // 1. 處理手機多點觸控（就算另一隻手正按住跳躍按鈕，這隻手一樣能打怪）
        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.phase == TouchPhase.Began)
                {
                    CheckScreenPositionHit(touch.position);
                }
            }
        }
        // 2. 處理電腦滑鼠點擊（在 Unity Editor 測試時用）
        else if (Input.GetMouseButtonDown(0))
        {
            CheckScreenPositionHit(Input.mousePosition);
        }
    }

    private void CheckScreenPositionHit(Vector2 screenPos)
    {
        // 把螢幕座標轉成 2D 世界座標
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

        // 檢查該位置是否碰到這個敵人身上的 Collider2D
        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        if (hit != null && hit.gameObject == gameObject)
        {
            TakeDamage();
        }
    }

    // 當滑鼠點擊到掛有此 2D 碰撞體 (Collider2D) 的物件時觸發
    private void TakeDamage()
    {
        if (isDead || !GameManager.Instance.isPlaying) return;

        AudioManager.Instance.PlayEnemyHurtSFX();
        currentHp--;
        UpdateHPUI();

        if (currentHp <= 0)
        {
            StartCoroutine(FallAndExplodeRoutine());
        }
    }

    private void UpdateHPUI()
    {
        if (hpText != null)
        {
            hpText.text = currentHp.ToString();
        }
    }

    private IEnumerator AttackRoutine()
    {
        while (!isDead)
        {
            yield return new WaitForSeconds(Random.Range(minAttackInterval, maxAttackInterval));
            
            if (!isDead && GameManager.Instance.isPlaying && player != null)
            {
                // 發射子彈
                Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                AudioManager.Instance.PlayAttackSFX();
            }
        }
    }

    // 【核心邏輯】死亡時往下掉，砸到地板再碎掉
    private IEnumerator FallAndExplodeRoutine()
    {
        isDead = true;
        
        // 關閉 UI 顯示
        if (hpText != null) hpText.gameObject.SetActive(false);

        // 加上 Rigidbody2D 讓它受地心引力往下掉
        Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 2f; // 掉快一點

        // 給它一點點隨機向上的微弱推力，營造「被擊中後先彈一下再墜落」的效果
        rb.AddForce(new Vector2(Random.Range(-1f, 1f), 3f), ForceMode2D.Impulse);

        // 這裡不要立刻銷毀，等著觸發 OnCollisionEnter2D 撞擊地面
        yield return null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 只有在死掉掉落、且撞到地板時才碎裂
        if (isDead && collision.gameObject.GetComponent<Ground>() != null)
        {
            // 呼叫你障礙物的 2D 碎裂爆炸代碼！
            Obstacle obstacleComponent = GetComponentInChildren<Obstacle>();
            if (obstacleComponent != null)
            {
                obstacleComponent.Explode();
            }
            else
            {
                // 如果敵人本身沒有 Obstacle 腳本，就直接銷毀
                Destroy(gameObject);
            }
        }
    }
}