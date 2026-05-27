using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    Collider2D checkpointCollider;
    Animator animator;

    private void Awake()
    {
        checkpointCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Life playerLife = collision.GetComponent<Life>();

            if (playerLife != null)
            {
                playerLife.SetRespawnPoint(transform);
            }

            animator.SetTrigger("Activate");
            checkpointCollider.enabled = false;
        }
    }
}
