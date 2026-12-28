using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("2D Explode 爆炸處理")]
    public int cubePerAxis = 5;         // 單邊分割成幾個小方塊（總共會生成 cubePerAxis * cubePerAxis 個）
    public float explosionForce = 10f;   // 2D 爆炸推力 (2D 的力道數值通常比 3D 小，可以從 10 開始調)
    public float explosionRadius = 5f;  // 爆炸波及半徑
    public float delayDestroy = 2f;     // 碎片延遲銷毀時間

    // 模擬爆炸效果
    public void Explode()
    {
        AudioManager.Instance.PlayExplodeSFX();
        // 取得原本障礙物的 SpriteRenderer 與圖片，讓碎片繼承原本的顏色與形狀
        SpriteRenderer originalSR = GetComponentInChildren<SpriteRenderer>();
        Sprite originalSprite = originalSR != null ? originalSR.sprite : null;
        Color originalColor = originalSR != null ? originalSR.color : Color.white;
        int originalSortingOrder = originalSR != null ? originalSR.sortingOrder : 0; // Sorting Order（圖層顯示順序）

        // 生成碎片
        for (int x = 0; x < cubePerAxis; x++)
        {
            for (int y = 0; y < cubePerAxis; y++)
            {
                CreatePiece2D(new Vector2(x, y), originalSprite, originalColor, originalSortingOrder);
            }
        }

        Destroy(gameObject);
    }

    // 生成 2D 碎片並賦予爆炸推力，碎片編號(coordinates)
    void CreatePiece2D(Vector2 coordinates, Sprite sprite, Color color, int sortingOrder)
    {
        GameObject piece = new GameObject("ExplosionPiece");

        SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        // 讓碎片渲染層級比原本高 1，確保不被背景或其他元件遮擋
        sr.sortingOrder = sortingOrder + 1;

        // 設定碎片的縮放大小
        Vector3 pieceScale = new Vector3(transform.localScale.x / cubePerAxis, transform.localScale.y / cubePerAxis, 1f);
        piece.transform.localScale = pieceScale;

        // 計算碎片生成的 2D 世界座標位置
        // 找到障礙物左下角的座標，並加上碎片的一半大小(為了對齊原點)，讓碎片從左下角開始生成
        Vector2 firstPiecePos = (Vector2)transform.position - ((Vector2)transform.localScale / 2f) + ((Vector2)pieceScale / 2f); 
        Vector2 finalPos = firstPiecePos + Vector2.Scale(coordinates, (Vector2)pieceScale);
        piece.transform.position = new Vector3(finalPos.x, finalPos.y, transform.position.z);

        // 加入 2D 剛體與 2D 碰撞體
        Rigidbody2D rb2D = piece.AddComponent<Rigidbody2D>();
        piece.AddComponent<BoxCollider2D>();

        PlayerCollision player = FindFirstObjectByType<PlayerCollision>();
        if (player != null)
        {
            //  讓碎片的碰撞體忽略玩家的碰撞體，避免碎片飛出來砸到玩家反而造成二次傷害
            Physics2D.IgnoreCollision(
                piece.GetComponent<Collider2D>(),
                player.GetComponent<Collider2D>());
        }

        // 自定義 2D 爆炸力
        Vector2 explosionCenter = transform.position;
        Vector2 piecePos = piece.transform.position;
        Vector2 baseDirection = piecePos - explosionCenter; 
        
        float distance = baseDirection.magnitude;

        if (distance < explosionRadius)
        {
            float forceWearoff = 1f - (distance / explosionRadius);
            Vector2 randomDir = new Vector2(Random.Range(-0.2f, 0.2f), Random.Range(-0.2f, 0.2f));
            Vector2 finalDirection = (baseDirection.normalized + randomDir).normalized;

            float finalForce = explosionForce * forceWearoff;
            
            rb2D.AddForce(finalDirection * finalForce, ForceMode2D.Impulse);
            rb2D.AddTorque(Random.Range(-10f, 10f), ForceMode2D.Impulse);
        }

        // 設定時間到自動銷毀碎片
        Destroy(piece, delayDestroy);
    }
    
}
