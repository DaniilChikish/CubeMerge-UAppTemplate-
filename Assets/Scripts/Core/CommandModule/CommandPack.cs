using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace UApp.Core.Managers.Command
{
    /// <summary>
    /// Набор из последовательных команд которые выполняет <see cref="CommandManager"/>
    /// выполняющихся как единая команда
    /// </summary>
    public class CommandPack : ICommand
    {
        private readonly List<ICommand> _commands = new List<ICommand>();

        public async UniTask LaunchAsync()
        {           
            foreach (var command in _commands)
            {
                await command.LaunchAsync();
            }
        }

        /// <summary>
        /// Добавить команду на последовательное выполнение
        /// </summary>
        /// <param name="command"></param>
        public CommandPack Add(ICommand command)
        {
            _commands.Add(command);
            return this;
        }
    }
}