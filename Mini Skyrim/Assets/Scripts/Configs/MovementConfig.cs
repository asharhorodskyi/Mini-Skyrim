using System;
using UnityEngine;

[Serializable]
public class MovementConfig
{
    [field: SerializeField] public float WalkSpeed { get; private set; } = 5f;
    [field: SerializeField] public float JumpForce { get; private set; } = 5f;
    [field: SerializeField] public float Gravity { get; private set; } = -9.81f;
}