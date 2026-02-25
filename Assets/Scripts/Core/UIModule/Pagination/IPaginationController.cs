using System.Collections.Generic;

namespace UApp.Core.UI
{
    /// <summary>
    /// Интерфейс для пагинации с итератором для навигации по коллекции
    /// </summary>
    public interface IPaginationController<T>
    {
        int GetCurrentIndex();
        int SetIndexWithFilter(int indexSet);

        bool IsManyItemsInCollection();
        bool IsPossibleIndex(int indexRequest);
        bool IsPossibleNext();
        bool IsPossiblePrev();

        int NavigateIncrement(int increment);
        int NavigateNext();
        int NavigatePrev();

        IPaginationController<T> BuildPagination(List<T> someCollection, PaginationBehaviourMode currentMode = PaginationBehaviourMode.Nothing);
    }
}
