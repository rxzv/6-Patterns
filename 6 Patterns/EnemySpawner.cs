using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private int _maxEnemies = 10;
    private List<EnemyConfig> _enemyConfigs;
    private PlacementStrategy _placementStrategy;

    private IEnemyFactory _factory = new EnemyFactory();

    private void Start()
    {
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        for (int i = 0; i < _maxEnemies; i++)
        {
            EnemyFlyweight enemy = _factory.Create(_enemyConfigs[i % _enemyConfigs.Count]);
            enemy.transform.position = _placementStrategy.SetPosition(transform.position);
        }
    }
}