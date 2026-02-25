using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UApp.Core.UI
{
    /// <summary>
    /// Реализация пагинации с итератором для навигации по коллекции
    /// </summary>
    public class PaginationController<T> : IPaginationController<T>
    {
        private PaginationBehaviourMode _currentMode;

        private int _currentIndex;

        private List<T> _collectionList;

        public const int ValueMinDefault = 0;
        public const int ValueMany = 1;

        public const int ValueNext = 1;
        public const int ValuePrev = -1;

        public int GetCurrentIndex()
        {
            return _currentIndex;
        }

        public int SetIndexWithFilter(int indexSet)
        {
            _currentIndex = GetCalculateIndexWithLogic(indexSet);
            return _currentIndex;
        }

        public int NavigateIncrement(int increment)
        {
            int potentialIndex = _currentIndex + increment;
            SetIndexWithFilter(potentialIndex);
            return GetCurrentIndex();
        }

        public int NavigateNext()
        {
            return NavigateIncrement(ValueNext);
        }

        public int NavigatePrev()
        {
            return NavigateIncrement(ValuePrev);
        }

        public IPaginationController<T> BuildPagination(List<T> someCollection, PaginationBehaviourMode currentMode = PaginationBehaviourMode.Nothing)
        {
            _collectionList = someCollection;
            _currentMode = currentMode;
            return this;
        }

        private int GetCalculateIndexWithLogic(int indexPotential)
        {
            int maxValue = _collectionList.Count;

            switch (_currentMode)
            {
                case PaginationBehaviourMode.CycledLoop:
                    return RepeatInt(indexPotential, maxValue);
                case PaginationBehaviourMode.Clamped:
                    return Mathf.Clamp(indexPotential, ValueMinDefault, maxValue);

                default:
                    return indexPotential;
            }
        }

        public bool IsPossibleIndex(int indexRequest)
        {
            switch (_currentMode)
            {
                case PaginationBehaviourMode.CycledLoop:
                    return true;
                case PaginationBehaviourMode.Clamped:
                    return Enumerable.Range(ValueMinDefault, _collectionList.Count).Contains(indexRequest);

                default:
                    return true;
            }
        }

        public bool IsPossibleNext()
        {
            return IsPossibleIndex(GetCurrentIndex() + ValueNext);
        }

        public bool IsPossiblePrev()
        {
            return IsPossibleIndex(GetCurrentIndex() + ValuePrev);
        }

        public bool IsManyItemsInCollection()
        {
            return (_collectionList.Count > ValueMany);
        }

        public static int RepeatInt(int t, int lengh)
        {
            return (int)Mathf.Repeat(t, lengh);
        }
    }
}