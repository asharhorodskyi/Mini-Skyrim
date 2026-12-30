using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementSystem : ISystem
{
    private InputAction _move = InputSystem.actions.FindAction("Move");
    private InputAction _jump = InputSystem.actions.FindAction("Jump");
    private InputAction _look = InputSystem.actions.FindAction("Look");

    private World _world;
    private GameConfig _config;

    public PlayerMovementSystem(World world, GameConfig gameConfig)
    {
        _world = world;
        _config = gameConfig;
    }

    public void Tick(float deltaTime)
    {
        Vector2 move = _move.ReadValue<Vector2>();
        Vector2 look = _look.ReadValue<Vector2>();

        Vector3 direction = new Vector3(move.x, 0f, move.y);
        direction = Quaternion.Euler(0f, _world.Player.Yaw, 0f) * direction;

        _world.Player.Velocity = direction * _config.PlayerMovement.WalkSpeed;
        _world.Player.Position += _world.Player.Velocity * deltaTime;

        _world.Player.VerticalVelocity += _config.PlayerMovement.Gravity * deltaTime;
        _world.Player.Position += Vector3.up * _world.Player.VerticalVelocity * deltaTime;

        Vector3 rayStart = _world.Player.Position + Vector3.up * 0.5f;
        _world.Player.IsGrounded = Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, 0.6f);

        if (_world.Player.IsGrounded && _world.Player.VerticalVelocity <= 0f)
        {
            _world.Player.VerticalVelocity = 0f;
            _world.Player.Position = new Vector3(_world.Player.Position.x, hit.point.y, _world.Player.Position.z);
        }

        if (_jump.WasPressedThisFrame() && _world.Player.IsGrounded)
        {
            _world.Player.VerticalVelocity = _config.PlayerMovement.JumpForce;
        }
    }
}