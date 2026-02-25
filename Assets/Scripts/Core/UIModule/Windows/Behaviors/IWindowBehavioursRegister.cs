using System.Collections.Generic;
using Utility;

namespace UApp.Core.UI.Windows.Behaviors
{
    /// <summary>
    /// интерфейс регистратора поведений окон, его должны реализовывать все регистраторы вне простанства имен движка (Enixan.Engine)
    /// </summary>
    public interface IWindowBehavioursRegister
    {
        /// <summary>
        /// словарь, ключами - строковые айди команд, значения - экземпляры BehavioursRegisterEntry <see cref="ComponentRegisterEntry"/>>
        /// </summary>
        Dictionary<string, ComponentRegisterEntry> EntriesExtended { get; } 
    }
}