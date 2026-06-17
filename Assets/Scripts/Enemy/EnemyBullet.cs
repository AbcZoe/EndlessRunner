using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 8f;        // 子彈飛行速度
    public float lifeTime = 5f;     // 子彈最大存活時間

    private Rigidbody2D rb;

    private void Start()
    {
        // 1. 獲取子彈自身的 Rigidbody2D 組件
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            // 防呆：如果忘記掛剛體，動態幫它加上
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        // 確保子彈不會受到重力影響而往下掉
        rb.gravityScale = 0f;

        // 2. 尋找玩家
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        
        Vector2 moveDirection;

        if (player != null)
        {
            // 【核心公式】 目的地(玩家位置) - 出發地(子彈當前位置) = 方向向量
            moveDirection = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
            
            // 【選擇性效果】讓子彈的圖片旋轉，朝向玩家的方向（看起來更逼真）
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
        else
        {
            // 如果找不到玩家，預設往左邊飛
            moveDirection = Vector2.left;
        }

        // 3. 【關鍵修正】直接把計算好的方向乘上速度，賦予給剛體
        // 這樣做子彈就會從出生那一刻起，死死朝著玩家當時的位置筆直飛過去！
        rb.velocity = moveDirection * speed;

        // 4. 超過時間自動銷毀
        Destroy(gameObject, lifeTime); 
    }

    // 因為速度已經交給 Rigidbody2D 處理了，所以原本 Update 裡面的 Translate 必須完全刪除！

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 撞到玩家
        if (collision.CompareTag("Player"))
        {
            // 觸發玩家扣血邏輯
            PlayerCollision playerCollision = collision.GetComponent<PlayerCollision>();
            if (playerCollision != null)
            {
                playerCollision.HandleObstacleHit();
            }
            
            Destroy(gameObject); 
        }
        // 撞到地面也銷毀
        else if (collision.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}