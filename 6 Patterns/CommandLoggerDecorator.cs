using UnityEngine;

public class CommandLoggerDecorator : ICommand<IEntity>
{
    readonly ICommand<IEntity> _command;
    
    public CommandLoggerDecorator(ICommand<IEntity> command) => _command = command;

    public void Execute()
    {
        Debug.Log("CommandLoggerDecorator executed");
        _command.Execute();
    }
}