using Cysharp.Threading.Tasks;
using UApp.Core.UI.HUD;
using UApp.Core.UI.Windows.Controllers;
using UnityEngine;

namespace UApp.Core.UI.Interfaces
{
    /// <summary>
    /// Интерфейс контроллера окна.
    /// Определяет базовое взаимодействие с контроллерами окон.
    /// Нужен в порвую очередь менеджеру окон <see cref="IWindowManager"/>
    /// </summary>
    public interface IWindowController
    {
        GameObject gameObject { get; }
        Transform transform { get; }
        float WeightDisplace { get; }
        WindowStatesEnum State { get; }
        bool ReleaseWindowAfterClose { get; }
        HudState HudState { get; }
        bool DisableDefaultFader { get; }
        WindowMissClickEffect DefaultMissClickEffect { get; }
        void Initialize();
        void ResetTransform();
        UniTask OpenAsync(BaseWindowParams customParams, WindowMissClickEffect? missClickBehaviour);
        void FireClose();
        UniTask HideAsync();
        UniTask ShowAsync();
        UniTask ProcessClose(bool isPlayCloseAnimation = true);
        void CompleteOpen();
        /// <summary>
        /// Чи можна прожати кнопку закрити вікно
        /// </summary>
        bool CloseButtonInteractable { get; }
    }
}
