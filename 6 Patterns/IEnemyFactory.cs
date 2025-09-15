public interface IEnemyFactory
{
    EnemyFlyweight Create(EnemyConfig config);
}