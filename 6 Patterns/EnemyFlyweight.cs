using System.Collections.Generic;
using UnityEngine;

public class EnemyFlyweight : MonoBehaviour, IEntity
{
    public EnemyConfig Config { get; private set; }
    readonly Queue<ICommand<IEntity>> _commandQueue = new();
    
    public void Initialize(EnemyConfig config) => Config = config;
    
    public void QueueCommand(ICommand<IEntity> command) => _commandQueue.Enqueue(command);

    public void ExecuteCommand()
    {
        if (_commandQueue.Count > 0)
        {
            _commandQueue.Dequeue()?.Execute();
        }
    }

    private void Update()
    {
        ExecuteCommand();

        var newCommand = new BattleCommand.Builder(new List<IEntity> { this })
            .WithAction(_ => Debug.Log($"{Config.Type} does something"))
            .WithIsLogger()
            .Build();
        QueueCommand(newCommand);
    }
}