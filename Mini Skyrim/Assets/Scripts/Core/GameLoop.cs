using UnityEngine;
using System.Collections.Generic;

public class GameLoop : MonoBehaviour
{

    private List<ISystem> _systems = new List<ISystem>();

    private void Awake()
    {
        _systems.Add(new TestSystem());
    }

    private void Update()
    {
        foreach (ISystem system in _systems)
        {
            system.Tick(Time.deltaTime);
        }
    }


}
