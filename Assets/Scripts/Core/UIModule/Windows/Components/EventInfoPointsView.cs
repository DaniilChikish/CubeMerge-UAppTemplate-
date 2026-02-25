using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    ///Интерфейс вью для очков ивентов
    /// </summary>
    public interface IEventInfoPointsView
    {
        void EnableEventIcon(Sprite iconSprite, int count, bool isOverrideAvailable = true);
    }

    /// <summary>
    /// Вью для очков ивентов
    /// </summary>
    public class EventInfoPointsView : MonoBehaviour, IEventInfoPointsView
    {
        [SerializeField] private Image _challengeEventIcon;
        [SerializeField] private TMP_Text _challengeEventCounter;
        [SerializeField] private GameObject _container;

        [SerializeField] private string _textFormat = "{0}"; //x{0}

        public void EnableEventIcon(Sprite iconSprite, int count, bool isActiveState = true)
        {
            if (_challengeEventIcon == default)
                return;

            bool isActive = iconSprite != null && isActiveState;
            _container.SetActive(isActive);

            _challengeEventIcon.sprite = iconSprite;

            _challengeEventCounter.text = string.Format(_textFormat, count);
        }
    }
}