using UnityEngine;
using System.Collections.Generic;

public class GameLoop : MonoBehaviour
{

    private List<ISystem> _systems = new List<ISystem>();
    private World _world;
    [SerializeField] private GameConfig _config;

    private void Awake()
    {
        _world = new World();
        _systems.Add(new PlayerMovementSystem());
    }

    private void Update()
    {
        foreach (ISystem system in _systems)
        {
            system.Tick(Time.deltaTime);
        }
    }


}
