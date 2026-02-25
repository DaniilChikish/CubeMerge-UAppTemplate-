using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace UApp.Core.Managers.Command
{
    /// <summary>
    /// Набор из паралельных команд которые выполняет <see cref="CommandManager"/>
    /// выполняющихся как единая команда
    /// </summary>
    public class ParallelCommandPack : ICommand
    {
        private readonly List<ICommand> _paralellCommands = new List<ICommand>();

        private bool _parallelCompleted;

        public async UniTask LaunchAsync()
        {
            LaunchParallelCommandsAsync();
            await UniTask.WaitUntil(() => _parallelCompleted);
        }

        /// <summary>
        /// Добавить команду на паралельное выполнение
        /// </summary>
        /// <param name="command"></param>
        public ParallelCommandPack AddParallel(ICommand command)
        {
            _paralellCommands.Add(command);
            return this;
        }

        private async void LaunchParallelCommandsAsync()
        {
            if (_paralellCommands.Count > 0)
                await UniTask.WhenAll(_paralellCommands.Select(cmd => cmd.LaunchAsync()));
            _parallelCompleted = true;
        }
    }
}