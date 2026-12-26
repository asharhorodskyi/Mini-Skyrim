using UnityEngine;

public class Character
{
    public Vector3 Position { get; set; }
    public float Yaw { get; set; }
    public float Pitch { get; set; }
    public Vector3 Velocity { get; set; }
    public float VerticalVelocity { get; set; }
    public bool IsGrounded { get; set; }

}
