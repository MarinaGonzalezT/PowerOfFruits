using UnityEngine;

public class SwitchAIControl : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float detectionDistance = 1.5f;

    PatrolAIControl patrolAIControl;
    AIControl aiControl;
    CharacterController2D characterController2D;

    private void Awake()
    {
        patrolAIControl = GetComponent<PatrolAIControl>();
        aiControl = GetComponent<AIControl>();
        characterController2D = GetComponent<CharacterController2D>();
    }

    private void Start()
    {
        aiControl.SetTarget(target);
        aiControl.enabled = false;
        patrolAIControl.enabled = true;
    }

    private void Update()
    {
        if (target == null) return;

        float distanceToPlayer = Mathf.Abs(target.position.x - transform.position.x);

        if (distanceToPlayer <= detectionDistance)
        {
            patrolAIControl.enabled = false;
            aiControl.enabled = true;
        }
        else
        {
            aiControl.enabled = false;
            patrolAIControl.enabled = true;
        }
    }
}
