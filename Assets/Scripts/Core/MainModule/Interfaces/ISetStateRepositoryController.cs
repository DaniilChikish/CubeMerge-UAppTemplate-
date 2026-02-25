using System.Collections.Generic;

namespace UApp.Core.Main.Interfaces
{
    /// <summary>
    /// Репозиторий для изменений состояний для ISetState<T>
    /// </summary>
    public interface ISetStateRepositoryController<T> : IStateable<T>
    {
        void AddItem(ISetState<T> item);

        void AddRange(IList<ISetState<T>> items);
    }
}