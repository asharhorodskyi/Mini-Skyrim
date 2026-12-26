using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementSystem : ISystem
{
    private InputAction _move = InputSystem.actions.FindAction("Move");
    private InputAction _jump = InputSystem.actions.FindAction("Jump");
    private InputAction _look = InputSystem.actions.FindAction("Look");
    public void Tick(float deltaTime)
    {
        Vector2 move = _move.ReadValue<Vector2>();
        Vector2 look = _look.ReadValue<Vector2>();
        Debug.Log("Movements works" + move);
        Debug.Log("Look works" + look);

        if (_jump.WasPressedThisFrame())
        {
            Debug.Log("Jump works");
        }
    }
}
