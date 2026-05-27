using UnityEngine;

public class PatrolAIControl : MonoBehaviour
{
    [SerializeField] float patrolDistance = 3f;

    CharacterController2D characterController2D;
    Vector3 startPosition;
    bool movingRight = true;

    private void Awake()
    {
        characterController2D = GetComponent<CharacterController2D>();

        startPosition = transform.position;
    }

    private void Update()
    {
        Vector2 rawMove;

        if (movingRight)
        {
            rawMove = Vector2.right;

            if (transform.position.x >= startPosition.x + patrolDistance)
            {
                movingRight = false;
            }
        }
        else
        {
            rawMove = Vector2.left;

            if (transform.position.x <= startPosition.x - patrolDistance)
            {
                movingRight = true;
            }
        }

        characterController2D.SetRawMove(rawMove);
    }

    public void SetPatrolEnabled(bool enabled)
    {
        this.enabled = enabled;

        if (!enabled)
        {
            characterController2D.SetRawMove(Vector2.zero);
        }
    }
}
