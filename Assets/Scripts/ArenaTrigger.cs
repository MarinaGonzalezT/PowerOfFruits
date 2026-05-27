using UnityEngine;

public class ArenaTrigger : MonoBehaviour
{
    [SerializeField] GameObject arenaObjects;
    [SerializeField] GameObject exteriorObject;
    [SerializeField] GameObject arenaCamera;

    [Header("Enemy Generator")]
    [SerializeField] GameObject generateMushroom;
    [SerializeField] GameObject generateRed;
    [SerializeField] GameObject generateTroll;

    Collider2D triggerCollider;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
        arenaObjects.SetActive(false);
        generateMushroom.SetActive(false);
        generateRed.SetActive(false);
        generateTroll.SetActive(false);
        arenaCamera.SetActive(false);
        exteriorObject.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        arenaObjects.SetActive(true);
        generateMushroom.SetActive(true);
        generateRed.SetActive(true);
        generateTroll.SetActive(true);
        arenaCamera.SetActive(true);
        exteriorObject.SetActive(false);
        triggerCollider.enabled = false;
    }
}
