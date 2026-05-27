using UnityEngine;

public class StompReceiver : MonoBehaviour
{
    [SerializeField] HurtCollider enemyHurtCollider;
    [SerializeField] float bounceForce = 5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        Rigidbody2D playerRb = collision.GetComponent<Rigidbody2D>();

        if (playerRb == null || playerRb.linearVelocity.y >= 0f) return;

        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);

        enemyHurtCollider.NotifyHit(null);
    }
}
