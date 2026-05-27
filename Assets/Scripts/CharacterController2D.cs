using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CharacterController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float movementSpeed = 3f;
    [SerializeField] float jumpVelocity = 5f;

    [Header("Ground Check")]
    [SerializeField] float groundCheckDistance = 0.2f;
    [SerializeField] LayerMask groundLayerMask = Physics2D.DefaultRaycastLayers;

    [Header("Combat")]
    [SerializeField] Transform leftHit;
    [SerializeField] Transform rightHit;

    Rigidbody2D rb2D;
    Animator animator;
    SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        leftHit.gameObject.SetActive(false);
        rightHit.gameObject.SetActive(false);
    }

    const float moveThreshold = 0.1f;
    private void Update()
    {
        rb2D.linearVelocityX = rawMove.x * movementSpeed;
        bool isMoving = Math.Abs(rawMove.x) > moveThreshold;

        animator.SetBool("IsRunning", isMoving);

        if (isMoving)
            { spriteRenderer.flipX = rawMove.x < 0f; }

        animator.SetBool("IsGrounded", IsGrounded());
    }

    bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundLayerMask);

        return hit && hit.collider != null;
    }

    Vector2 rawMove;
    public void SetRawMove(Vector2 rawMove)
    {
        this.rawMove = rawMove;
    }

    public void Jump()
    {
        if (IsGrounded())
            { rb2D.linearVelocityY = jumpVelocity; }
    }

    public void Punch()
    {
        animator.SetTrigger("Punch");
    }

    const float deactivateHitDelay = 0.25f;
    public void OnAnimationPunch()
    {
        if (spriteRenderer.flipX)
        {
            leftHit.gameObject.SetActive(true);
            Invoke(nameof(DeactivateHits), deactivateHitDelay);
        }
        else
        {
            rightHit.gameObject.SetActive(true);
            Invoke(nameof(DeactivateHits), deactivateHitDelay);
        }
    }

    void DeactivateHits()
    {
        leftHit.gameObject.SetActive(false);
        rightHit.gameObject.SetActive(false);
    }

    public void IncreaseJump(float amount)
    {
        jumpVelocity += amount;
    }

    public void SetInstantKill(bool value)
    {
        leftHit.GetComponent<HitCollider>().InstantKill = value;
        rightHit.GetComponent<HitCollider>().InstantKill = value;
    }
}
