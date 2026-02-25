using Cysharp.Threading.Tasks;
using UApp.Client.Signals;
using UApp.Client.UI.Components;

namespace UApp.Client.UI.Workers
{
    /// <summary>
    /// Интерфейс для обработчиков которые выполняют визуальное отображение процесса получения награды
    /// </summary>
    public interface IRewardWorker
    {
        /// <summary>
        /// Higher priority first
        /// </summary>
        int Priority { get; }
        UniTask Initialize(ItemsViewManagerConfig config);
        
        /// <summary>
        /// Может ли текущий воркер выполнить получения реварда?
        /// </summary>
        bool CanExecute(RewardSignal signal);
        
        /// <summary>
        /// Выполнить получения реварда
        /// </summary>
        void Execute(RewardSignal signal);
    }
}