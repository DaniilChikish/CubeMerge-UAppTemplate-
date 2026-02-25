using System;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Элемент таба окна который управляется <see cref="UiTabController"/>.
    /// Этот скрипт только визуально отображает состояние таба вкл. и выкл. через методы <see cref="Activate"/> и <see cref="Deactivate"/>
    /// и тригерит событие <see cref="OnClick"/> которое слушает <see cref="UiTabController"/> и уже контроллер выключает предыдущий таб и включает текущий.
    /// Если нужно новое визуальное представление таба нужно отнаследовать этот класс и переопределить методы вкл. и выкл.
    /// </summary>
    public abstract class BaseUiTabElement : MonoBehaviour, IUiTabElement
    {
        [SerializeField] private int _key;
        [SerializeField] protected Button button;
        public int Key { get => _key; set => _key = value; }
        public Action<int> OnClick { get; set; }

        protected virtual void Awake()
        {
            button.onClick.AddListener(() => OnClick?.Invoke(Key));
        }
        
        public bool IsActive { get; }
        
        public abstract void Activate();

        public abstract void Deactivate();

        public virtual void ForceActiveState() { }

        public virtual void ForceInactiveState() { }
        public virtual void SetTitle(string key) { }
    }

    public interface IUiTabElement
    {
        int Key { get; set; }
        Action<int> OnClick { get; set; }
        GameObject gameObject { get;}
        void Activate();
        void Deactivate();
        bool IsActive { get; }
        void ForceActiveState();
        void ForceInactiveState();
        void SetTitle(string key);
    }
}
