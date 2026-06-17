using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [Header("護盾設定")]
    [SerializeField] private float shieldDuration = 2f;
    [SerializeField] private float flashSpeed = 5f;
    private bool isShielding = false;

    [Header("衝刺設定")]
    [SerializeField] private float boostDuration = 5f;
    private float boostTimer = 2.5f;
    private bool isBoosting = false;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;    

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        GameManager.Instance.onPlay.AddListener(ActivatePlayer);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onPlay.RemoveListener(ActivatePlayer);
        }
    }

    private void ActivatePlayer()
    {
        gameObject.SetActive(true);
        isShielding = false;
        isBoosting = false;
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Obstacle>() != null)
        {

            if (isBoosting)
            {
                Debug.Log("加速衝刺中，無視障礙物！");
                collision.gameObject.GetComponent<Obstacle>().Explode();
                return;
            }

            HandleObstacleHit();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Coin>() != null)
        {
            Destroy(other.gameObject);
            GameManager.Instance.AddScore();
        }

        if (other.GetComponent<Shield>() != null)
        {
            AudioManager.Instance.PlayGetItemSFX();
            Destroy(other.gameObject);
            GameManager.Instance.CollectShield();
        }

        if (other.GetComponent<Star>() != null)
        {
            AudioManager.Instance.PlayGetItemSFX();
            Destroy(other.gameObject);
            EatBoostItem();
        }

    }

    public void HandleObstacleHit()
    {
        if (isShielding || isBoosting)
        {
            return;
        }

        CameraShake cameraShake = Camera.main.GetComponent<CameraShake>();
        if (cameraShake != null)
        {
            AudioManager.Instance.PlayDamageSFX();
            if (GameManager.Instance.GetShieldCount() > 0)
            {
                cameraShake.start = true;
                GameManager.Instance.DeductShield();
                StartCoroutine(ActivateShield());
            }
            else
            {
                cameraShake.start = true;
                GameManager.Instance.LoseLife();
                StartCoroutine(ActivateShield());
            }
        }
    }

    private IEnumerator ActivateShield()
    {
        isShielding = true;
        float elapsedTime = 0f;

        while (elapsedTime < shieldDuration)
        {
            spriteRenderer.color = new Color(1f, 1f, 1f, Mathf.PingPong(Time.time * flashSpeed, 1f));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        spriteRenderer.color = originalColor;
        isShielding = false;
    }

    private void EatBoostItem()
    {
        boostTimer += boostDuration;

        if (!isBoosting)
        {
            // 尋找場底的 Spawner 組件（假設 Spawner 掛在某個叫 Spawner 的 GameObject 上）
            Spawner spawner = FindFirstObjectByType<Spawner>(); 
            
            if (spawner != null)
            {
                StartCoroutine(ActivateBoost(spawner));
            }
            else
            {
                Debug.LogError("場景中找不到 Spawner，無法加速！");
            }
        }
    }

    private IEnumerator ActivateBoost(Spawner spawner)
    {
        isBoosting = true;
        spawner.StartBoostSpeed(); //地圖加速

        while (boostTimer > 0f)
        {
            boostTimer -= Time.deltaTime;
            spriteRenderer.color = new Color(1f, 0.92f, 0.016f, Mathf.PingPong(Time.time * 10f, 0.4f) + 0.6f);
            yield return null; // 等待下一幀
        }

        boostTimer = 0f;
        isBoosting = false;
        spawner.EndBoostSpeed(); //地圖恢復正常速度
        spriteRenderer.color = originalColor; 
    }

}
