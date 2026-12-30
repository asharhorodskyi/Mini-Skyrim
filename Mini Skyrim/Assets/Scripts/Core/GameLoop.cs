using System.Collections.Generic;
using UnityEngine;

public class GameLoop : MonoBehaviour
{
    private List<ISystem> _systems = new List<ISystem>();
    private List<IFixedSystem> _fixedSystems = new List<IFixedSystem>();
    private World _world;
    [SerializeField] private GameConfig _config;

    private void Awake()
    {
        _world = new World();
        _systems.Add(new PlayerMovementSystem(_world, _config));
    }

    private void Update()
    {
        foreach (ISystem system in _systems)
        {
            system.Tick(Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        foreach (IFixedSystem fixedSystem in _fixedSystems)
        {
            fixedSystem.FixedTick(Time.fixedDeltaTime);
        }
    }
}