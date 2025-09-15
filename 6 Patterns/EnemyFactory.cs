using UnityEngine;

public class EnemyFactory : IEnemyFactory
{
    public EnemyFlyweight Create(EnemyConfig config)
    {
        GameObject enemty = GameObject.Instantiate(config.Prefab);
        EnemyFlyweight enemyComponent = enemty.GetComponent<EnemyFlyweight>();
        enemyComponent.Initialize(config);
        return enemyComponent;
    }
}