using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UniRx;

namespace UApp.Core.Managers.Command
{
    /// <summary>
    /// Может выполнить команду или набор команд <see cref="CommandPack"/>
    /// Команды регистрируются сигналом <see cref="RegisterCommandSignal"/>.
    /// </summary>
    public class CommandManager : ICommandManager
    {
        private readonly List<RegisterCommandSignal> _commandQueue;
        protected List<IDisposable> disposables = new List<IDisposable>();

        public bool Working { get; private set; }
        private RegisterCommandSignal _commandInProgress;

        public CommandManager()
        {
            _commandQueue = new List<RegisterCommandSignal>();
        }

        public void Initialize()
        {
            MessageBroker.Default.Receive<RegisterCommandSignal>().Subscribe(OnRegisterCommand).AddTo(disposables);
        }

        /// <summary>
        /// фабричный метод создания команд по их типу, с указанием дженерик параметра для возвращения конкретного типа
        /// </summary>
        /// <param name="type">тип команды</param>
        /// <param name="args">параметры конструктора команды</param>
        /// <typeparam name="T">джеенрик параметр для возвращения конкретного типа</typeparam>
        /// <returns>инстанс команды</returns>

        public T CreateCommandByType<T>(Type type, params object[] args)
        {
            return (T)Activator.CreateInstance(type, args);
        }

        private void OnRegisterCommand(RegisterCommandSignal signal)
        {
            _commandQueue.Add(signal);
            if (!Working)
                WorkAsync();
        }

        /// <summary>
        /// Выполнить команды по очереди в зависимости от веса
        /// </summary>
        private async void WorkAsync()
        {
            Working = true;
            await UniTask.NextFrame();

            while (_commandQueue.Count > 0)
            {
                //ищем самую приоритетную комманду
                var command = _commandQueue[0];
                for (var i = 1; i < _commandQueue.Count; i++)
                {
                    if (command.Weight < _commandQueue[i].Weight)
                        command = _commandQueue[i];
                }

                _commandQueue.Remove(command);
                _commandInProgress = command;
                await command.Command.LaunchAsync();
                _commandInProgress = null;
            }

            Working = false;
        }
        public void Dispose()
        {
            foreach (var entry in disposables)
            {
                entry.Dispose();
            }
            disposables.Clear();
        }
    }
}