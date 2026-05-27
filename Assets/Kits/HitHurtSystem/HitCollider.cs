using UnityEngine;

public class HitCollider : MonoBehaviour
{
    [SerializeField] bool instantKill;
    public bool InstantKill
    {
        get { return instantKill; }
        set { instantKill = value; }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        HurtCollider hurtCollider = collision.GetComponent<HurtCollider>();

        hurtCollider?.NotifyHit(this);
    }
}
