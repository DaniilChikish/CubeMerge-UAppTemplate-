using UApp.Core.UI.Components.Statemachine;
using TMPro;
using UnityEngine;

namespace UApp.Core.UI.Components
{
    public class TimerView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _timerText;
        [SerializeField] private GameObject _containerTimerObj; //[SerializeField] private ToggleComponent _toggleCoomponentBooster; //TODO: change font, implement in dev
        [SerializeField] private GameObject _boosterArrow;

        [SerializeField] private ChangeFontMaterialPresset<bool> _changeFontMaterial;
        [SerializeField] private ChangeFontTMProColor<bool> _changeFontColor;
        
        [SerializeField] private ToggleableComponent _toggleableComponent;

        private void Start()
        {
            Init();
        }

        private void Init()
        {
            if (!_toggleableComponent)
                return;
            _toggleableComponent.AddItem(_changeFontMaterial);
            _toggleableComponent.AddItem(_changeFontColor);
            SetActiveBooster(_toggleableComponent.GetState());
        }

        public TMP_Text GetTimerText()
        {
            return _timerText;
        }

        public void SetActiveBooster(bool isActive)
        {
            _toggleableComponent?.SetState(isActive, true);

            _boosterArrow?.SetActive(isActive);

            //_toggleCoomponentBooster.SetState(isActive); //TODO
        }

        public void SetActiveTrailPassBooster()
        {
            _toggleableComponent?.SetState(true, true);
            _boosterArrow?.SetActive(true);
        }

        public void SetActiveTimerContainer(bool isActive)
        {
            _containerTimerObj.SetActive(isActive);
        }
    }
}