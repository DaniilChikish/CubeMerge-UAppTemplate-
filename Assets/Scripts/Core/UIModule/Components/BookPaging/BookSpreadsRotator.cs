using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UApp.Core.UI.Components.BookPaging
{
    /// <summary>
    /// Проиводит переход по разворотам книги, вычисляет индексы страниц для левой/правой сторон разворота
    /// </summary>
    public class BookSpreadsRotator
    {
        public int BookSpreadIndex { get; private set; }
        
        private readonly List<BookSpread> _bookSpreads;
        private readonly IBookSpreadsPresenter _bookSpreadsPresenter;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="numPages"> общее кол-во страниц в книге </param>
        /// <param name="bookSpreadsPresenter">презентер визуализирующий контент на соотв. страницах текущего разворота</param>
        public BookSpreadsRotator(int numPages, IBookSpreadsPresenter bookSpreadsPresenter)
        {
            _bookSpreadsPresenter = bookSpreadsPresenter;
            _bookSpreads = new List<BookSpread>();
            
            var numSpreads = Mathf.CeilToInt((float)numPages / 2);
            var index = 0;
            for (var i = 0; i < numSpreads; i++)
            {
                _bookSpreads.Add(new BookSpread(index, index + 1));
                index += 2;
            }
        }

        /// <summary>
        /// Открывает книгу на нужном развороте исходя из индекса актуальной страницы
        /// </summary>
        /// <param name="pageIndex">индекс актуальной страницы</param>
        public void OpenBook(int pageIndex)
        {
            BookSpreadIndex = GetBookSpreadIndexByPageIndex(pageIndex);
            _bookSpreadsPresenter.DisplayBookSpread(GetBookSpread());
        }

        /// <summary>
        /// Получить индекс разворота по индексу актуальной страницы
        /// </summary>
        /// <param name="pageIndex">индекс актуальной страницы</param>
        /// <returns></returns>
        public int GetBookSpreadIndexByPageIndex(int pageIndex)
        {
            var bookSpread = _bookSpreads.FirstOrDefault(x => x.LeftPage == pageIndex || x.RightPage == pageIndex);
            // Debug.Log($"Paging > {string.Join(",", bookSpread)}");
            return _bookSpreads.IndexOf(bookSpread);
        }
        
        /// <summary>
        /// Обрабатывает запрос на показ предыдущего разворота книги
        /// </summary>
        public void RequestToShowPreviousBookSpread()
        {
            if(BookSpreadIndex <= 0)
                return;
            
            BookSpreadIndex--;
            _bookSpreadsPresenter.DisplayBookSpread(GetBookSpread());
        }
        
        /// <summary>
        /// Обрабатывает запрос на показ следующего разворота книги
        /// </summary>
        public void RequestToShowNextBookSpread()
        {
            if(BookSpreadIndex >= _bookSpreads.Count)
                return;
            
            BookSpreadIndex++;
            _bookSpreadsPresenter.DisplayBookSpread(GetBookSpread());
        }

        private BookSpread GetBookSpread() => _bookSpreads[BookSpreadIndex];
        
        public class BookSpread
        {
            public readonly int LeftPage;
            public readonly int RightPage;

            public BookSpread(int leftPage, int rightPage)
            {
                LeftPage = leftPage;
                RightPage = rightPage;
            }
        }
    }
}