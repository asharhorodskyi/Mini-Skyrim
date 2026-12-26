using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Mini Skyrim/Game Config")]
public class GameConfig : ScriptableObject
{
    [SerializeField] private float _walkSpeed = 5f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private float _mouseSensitivity = 0.1f;

    public float WalkSpeed => _walkSpeed;
    public float JumpForce => _jumpForce;
    public float MouseSensitivity => _mouseSensitivity;
}
