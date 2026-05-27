using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    CharacterController2D characterController2D;

    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference jump;
    [SerializeField] InputActionReference punch;
    [SerializeField] InputActionReference pause;

    Life life;

    private void Awake()
    {
        characterController2D = GetComponent<CharacterController2D>();

        life = GetComponent<Life>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        jump.action.Enable();
        punch.action.Enable();
        pause.action.Enable();

        move.action.performed += OnMove;
        move.action.canceled += OnMove;
        jump.action.performed += OnJump;
        punch.action.performed += OnPunch;
        pause.action.performed += OnPause;

        life.onLifeDepleted.AddListener(OnLifeDepleted);
    }

    private void OnDisable()
    {
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
        jump.action.performed -= OnJump;
        punch.action.performed -= OnPunch;
        pause.action.performed -= OnPause;

        move.action.Disable();
        jump.action.Disable();
        punch.action.Disable();
        pause.action.Disable();

        life.onLifeDepleted.RemoveListener(OnLifeDepleted);
    }

    private void OnLifeDepleted(float arg0)
    {
        gameObject.SetActive(false);
        Invoke(nameof(Resurrect), 1f);
    }

    void Resurrect()
    {
        gameObject.SetActive(true);
        life.Restart();
    }

    Vector2 rawMove;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMove = ctx.ReadValue<Vector2>();
        characterController2D.SetRawMove(rawMove);
    }

    private void OnJump(InputAction.CallbackContext ctx)
    {
        characterController2D.Jump();
    }

    private void OnPunch(InputAction.CallbackContext ctx)
    {
        characterController2D.Punch();
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        FindAnyObjectByType<PauseMenu>().TogglePause();
    }
}
