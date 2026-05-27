using UnityEngine;
using UnityEngine.Events;

public class Life : MonoBehaviour
{
    [SerializeField] float startLife = 1f;
    [SerializeField] float damagePerHit = 0.3f;

    [Header("Respawn")]
    [SerializeField] bool respawnOnDeath = true;
    [SerializeField] Transform respawnPoint;

    public UnityEvent<float, float> onLifeChanged;
    public UnityEvent<float> onLifeDepleted;

    HurtCollider hurtCollider;
    Rigidbody2D rb2D;

    float currentLife;
    Vector3 initialPosition;

    [SerializeField] bool debugReceiveDamage;
    private void OnValidate()
    {
        if (debugReceiveDamage)
        {
            debugReceiveDamage = false;
            OnHitReceived();
        }
    }

    private void Awake()
    {
        hurtCollider = GetComponent<HurtCollider>();
        rb2D = GetComponent<Rigidbody2D>();
        currentLife = startLife;
        initialPosition = transform.position;
    }

    private void OnEnable()
    {
        hurtCollider.onHitReceived.AddListener(OnHitReceived);
    }

    private void OnDisable()
    {
        hurtCollider.onHitReceived.RemoveListener(OnHitReceived);
    }

    private void OnHitReceived()
    {
        if (currentLife <= 0f) return;

        if (hurtCollider.LastHitCollider != null && hurtCollider.LastHitCollider.InstantKill)
            { currentLife = 0f; }
        else
            { currentLife -= damagePerHit; }

        currentLife = Mathf.Clamp(currentLife, 0f, startLife);
        onLifeChanged.Invoke(currentLife, startLife);

        if (currentLife <= 0f)
        {
            onLifeDepleted.Invoke(startLife);

            if (respawnOnDeath)
                { Respawn(); }
        }
    }

    internal void Restart()
    {
        currentLife = startLife;
        onLifeChanged.Invoke(currentLife, startLife);
    }

    internal void Respawn()
    {
        Vector3 targetPosition = respawnPoint != null ? respawnPoint.position : initialPosition;

        transform.position = targetPosition;

        if (rb2D != null)
        {
            rb2D.linearVelocity = Vector2.zero;
        }

        Restart();
    }

    public void SetRespawnPoint(Transform newRespawnPoint)
    {
        respawnPoint = newRespawnPoint;
    }
}
