using UnityEngine;

public class TestSystem : ISystem
{
    public void Tick(float deltaTime)
    {
        Debug.Log("Tick:" + deltaTime);
    }
}
