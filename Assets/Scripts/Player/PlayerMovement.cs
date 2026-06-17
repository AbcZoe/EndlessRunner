using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform GFX;
    [SerializeField] private float jumpdForce = 10f;
    [SerializeField] private Transform feetPos;
    [SerializeField] private float groundDistance = 0.25f;
    [SerializeField] private float jumpTime = 0.3f;
    [SerializeField] private float crouchHeight = 0.5f;

    private bool isGrounded = false;
    private bool isJumping = false;
    private float jumpTimer;

    private void Update()
    {
        isGrounded = CheckGround();

        #region Jumping
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            isJumping = true;
            rb.velocity = Vector2.up * jumpdForce;
        }

        if (isJumping && Input.GetKey(KeyCode.W))
        {
            if (jumpTimer <= jumpTime)
            {
                rb.velocity = Vector2.up * jumpdForce;
                jumpTimer += Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        if (Input.GetKeyUp(KeyCode.W))
        {
            isJumping = false;
            jumpTimer = 0f;
        }
        #endregion

        #region Crouching
        if (Input.GetKey(KeyCode.D) && isGrounded)
        {
            GFX.localScale = new Vector3(GFX.localScale.x, crouchHeight, GFX.localScale.z);
        }

        if (isJumping && Input.GetKey(KeyCode.D))
        {
            GFX.localScale = new Vector3(GFX.localScale.x, 1f, GFX.localScale.z);
        }

        if (Input.GetKeyUp(KeyCode.D))
        {
            GFX.localScale = new Vector3(GFX.localScale.x, 1f, GFX.localScale.z);
        }
        #endregion

    }

    private bool CheckGround()
    {
        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                feetPos.position,
                groundDistance);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponent<Ground>() != null)
            {
                return true;
            }
        }

        return false;
    }

}
