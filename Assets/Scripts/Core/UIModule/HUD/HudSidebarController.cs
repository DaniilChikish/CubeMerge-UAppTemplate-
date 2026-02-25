using UApp.Core.UI.HUD;
using UApp.Core.UI.Signals;
using UniRx;
using UnityEngine;

namespace UApp.Core.UI.HUD
{
    /// <summary>
    /// Дополнительные кнопки которые добавляем на Hud
    /// Пример акции или квесты
    /// </summary>
    public class HudSidebarController : MonoBehaviour
    {
        [SerializeField] private HudGroup group;

        private void Start()
        {
            MessageBroker.Default.Receive<AddButtonToHudSidebarSignal>().Subscribe(OnAddButton).AddTo(this);
        }

        private void OnAddButton(AddButtonToHudSidebarSignal signal)
        {
            if (group != signal.side)
            {
                return;
            }

            signal.button.transform.SetParent(transform);
            signal.button.transform.localScale = Vector3.one;
        }
    }
}