using Cysharp.Threading.Tasks;
using UApp.Client.Managers;
using UApp.Client.Signals;

namespace UApp.Client.UI.Workers
{
    /// <summary>
    /// Интерфейс для обработчика который выполняют визуальное отображение процесса списания материалов
    /// </summary>
    public interface ISpentWorker
    {
        UniTask Initialize(ItemsViewTransactionManager itemsViewTransactionManager);
        void OnSpent(SpentSignal signal);
    }
}
