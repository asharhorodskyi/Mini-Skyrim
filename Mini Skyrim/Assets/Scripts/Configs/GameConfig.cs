using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Mini Skyrim/Game Config")]
public class GameConfig : ScriptableObject
{
    [field: SerializeField] public MovementConfig PlayerMovement { get; private set; }
    [field: SerializeField] public float MouseSensitivity { get; private set; } = 0.1f;
}
