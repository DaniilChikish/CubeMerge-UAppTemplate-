using Cysharp.Threading.Tasks;
using UApp.Core.UI.Components;
using UApp.Core.UI.Windows.Components;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utility.Extensions;

namespace UApp.Core.UI.Windows.CommonElements
{
    public class TabsCounterAdapter : MonoBehaviour
    {
        [SerializeField] private List<CompactExpandableTabElement> currentReferences;
        [SerializeField] private List<CounterDisplayComponent> countersComponents;

        private void Start()
        {
            Init();
        }

        public List<CounterDisplayComponent> GetCountersComponentsList()
        {
            if (countersComponents.IsNullOrEmpty())
                Init();

            return countersComponents;
        }

        public void Init()
        {
            countersComponents = currentReferences.Select(x => x.GetCounterComponent()).ToList();
        }

        public void SetValuesCounters(List<int> setCounts)
        {
            var currentCounters = GetCountersComponentsList();
            for (int i = default; i < setCounts.Count; i++)
            {
                currentCounters[i].SetValue(setCounts[i]);
            }
        }
    }
}