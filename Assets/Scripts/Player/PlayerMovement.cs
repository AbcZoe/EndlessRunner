using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform GFX; // 角色的圖形
    [SerializeField] private float jumpdForce = 10f;
    [SerializeField] private Transform feetPos;
    [SerializeField] private float groundDistance = 0.25f; // 判斷角色是否在地面上的距離
    [SerializeField] private float jumpTime = 0.3f; // 控制跳躍持續時間，用來製造「按久跳躍鍵跳得更高」的效果
    [SerializeField] private float crouchHeight = 0.5f; // 蹲下時的高度

    private bool isGrounded = false;
    private bool isJumping = false;
    private float jumpTimer;

    // 記錄 UI 按鈕是否正在被按住
    private bool isJumpButtonHeld = false;
    private bool isCrouchButtonHeld = false;

    private void Update()
    {
        isGrounded = CheckGround();

        // 合併鍵盤與按鈕的「按住」狀態
        bool jumpHeld = Input.GetKey(KeyCode.W) || isJumpButtonHeld;
        bool crouchHeld = Input.GetKey(KeyCode.D) || isCrouchButtonHeld;

        #region Jumping
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            StartJump();
        }

        if (isJumping && jumpHeld)
        {
            if (jumpTimer <= jumpTime)
            {
                rb.velocity = Vector2.up * jumpdForce; // 持續施加向上的力
                jumpTimer += Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        if (!jumpHeld)
        {
            StopJump();
        }
        #endregion

        #region Crouching
        if (crouchHeld && isGrounded && !isJumping)
        {
            GFX.localScale = new Vector3(GFX.localScale.x, crouchHeight, GFX.localScale.z);
        }
        else
        {
            GFX.localScale = new Vector3(GFX.localScale.x, 1f, GFX.localScale.z);
        }
        #endregion

    }

    private void StartJump()
    {
        isJumping = true;
        rb.velocity = Vector2.up * jumpdForce;
    }

    private void StopJump()
    {
        isJumping = false;
        jumpTimer = 0f;
    }

    // 給跳躍按鈕呼叫的方法
    public void OnJumpButtonDown()
    {
        isJumpButtonHeld = true;
        if (isGrounded)
        {
            StartJump();
        }
    }

    public void OnJumpButtonUp()
    {
        isJumpButtonHeld = false;
        StopJump();
    }

    // 給蹲下按鈕呼叫的方法
    public void OnCrouchButtonDown()
    {
        isCrouchButtonHeld = true;
    }

    public void OnCrouchButtonUp()
    {
        isCrouchButtonHeld = false;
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
