using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Utility.Extensions;

namespace UApp.Core.UI
{
    public static class ViewDataProviderExtensions
    {
        public static void ProvideViewData<Tview, Tdata>(IEnumerable<Tview> views, IEnumerable<Tdata> data, Action<Tview, Tdata> actionProvide) where Tview : MonoBehaviour
        {
            if (views.IsNullOrEmpty())
                return;

            int viewCount = views.Count();
            int dataCount = -1;
            if (!data.IsNullOrEmpty())
                dataCount = data.Count();

            for (int i = 0; i < viewCount; i++)
            {
                var isExistData = i < dataCount;
                Tview currentView = views.ElementAt(i);

                currentView.gameObject.SetActive(isExistData);

                if (isExistData)
                {
                    Tdata currentData = data.ElementAt(i);
                    actionProvide?.Invoke(currentView, currentData);
                }
            }
        }
    }
}
