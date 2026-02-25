using Cysharp.Threading.Tasks;

namespace UApp.Core.Managers.Command
{
    /// <summary>
    /// Команда которую выполняет <see cref="CommandManager"/>
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Выполнить команду
        /// </summary>
        UniTask LaunchAsync();
    }
}