using System;
using System.Collections.Generic;

public class BattleCommand : ICommand<IEntity>
{
    public List<IEntity> targets;
    public Action<IEntity> action = delegate { };
    
    private BattleCommand() {}

    public void Execute()
    {
        foreach (var t in targets)
        {
            action?.Invoke(t);
        }
    }
    
    public class Builder
    {
        private readonly BattleCommand _command = new BattleCommand();
        private bool _isLoggerEnabled;

        public Builder(List<IEntity> targets = default)
        {
            _command.targets = targets ?? new List<IEntity>();
        }

        public Builder WithAction(Action<IEntity> action)
        {
            _command.action = action;
            return this;
        }

        public Builder WithIsLogger()
        {
            _isLoggerEnabled = true;
            return this;
        }
        
        public ICommand<IEntity> Build() => _isLoggerEnabled ? new CommandLoggerDecorator(_command) : _command;
    }
}