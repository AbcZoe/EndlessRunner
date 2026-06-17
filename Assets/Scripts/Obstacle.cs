using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    GameManager gm;
    [SerializeField] private float destroyX = -12f;

    private void Start()
    {
        gm = GameManager.Instance;
        gm.onGameOver.AddListener(ClearAllObstacle);
    }

    private void Update()
    {
        if (transform.position.x <= destroyX)
        {
            Destroy(gameObject);
        }
    }

    public void ClearAllObstacle()
    {
        Destroy(gameObject);
    }

}
