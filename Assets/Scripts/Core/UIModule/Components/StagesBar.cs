using System.Collections.Generic;
using UnityEngine;

namespace UApp.Core.UI.Components
{
    [System.Serializable]
    public class StagesBar
    {
        [SerializeField] private List<GameObject> _allStages;
        [SerializeField] private GameObject _container;

        public void SetProgress(int progress)
        {
            for (int i = default; i < _allStages.Count; i++)
            {
                _allStages[i].SetActive(i <= progress);
            }
        }

        public void SetActiveContainer(bool isActive)
        {
            _container.SetActive(isActive);
        }
    }
}