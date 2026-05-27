using UnityEngine;
using UnityEngine.Events;

public class HurtCollider : MonoBehaviour
{
    public UnityEvent onHitReceived;
    public HitCollider LastHitCollider { get; private set; }

    public void NotifyHit(HitCollider hitCollider)
    {
        LastHitCollider = hitCollider;
        onHitReceived.Invoke();
    }
}
