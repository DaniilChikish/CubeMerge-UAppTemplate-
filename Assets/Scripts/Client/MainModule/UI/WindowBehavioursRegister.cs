
using UApp.Core.UI.Windows.Behaviors;
using System;
using System.Collections.Generic;
using UnityEngine;
using Utility;
using Zenject;

namespace UApp.Client.UI.Window.Behaviours
{
    /// <summary>
    /// Регистратор поведений окон для возможности впоследствии получить тип нужного поведения по ключу и инстанцировать его
    /// </summary>
    public class WindowBehavioursRegister
    {
        /// <summary>
        /// словарь, ключами - строковые айди команд, значения - экземпляры BehavioursRegisterEntry <see cref="ComponentRegisterEntry"/>>
        /// </summary>
        private readonly Dictionary<string, ComponentRegisterEntry> _behavioursEntries = new Dictionary<string, ComponentRegisterEntry>
        {
            {NormalWindowBehaviour.Key, new ComponentRegisterEntry(typeof(NormalWindowBehaviour))},
            {PopUpWindowBehaviour.Key, new ComponentRegisterEntry(typeof(PopUpWindowBehaviour))},
            {HideOtherWindowBehaviour.Key, new ComponentRegisterEntry(typeof(HideOtherWindowBehaviour))},
            {ForcedWindowBehaviour.Key, new ComponentRegisterEntry(typeof(ForcedWindowBehaviour))},
            {CowardlyWindowBehaviour.Key, new ComponentRegisterEntry(typeof(CowardlyWindowBehaviour))},
            {CloseOtherWindowBehaviour.Key, new ComponentRegisterEntry(typeof(CloseOtherWindowBehaviour))},
            {AutoCloseWindowBehaviour.Key, new ComponentRegisterEntry(typeof(AutoCloseWindowBehaviour))},
            {LeaveLowestWindowBehaviour.Key, new ComponentRegisterEntry(typeof(LeaveLowestWindowBehaviour))}
        };
        
        private List<IWindowBehavioursRegister> _extendedRegisters;
        
        /// <summary>
        /// в конструкторе резолвим регистраторы реализующие интерфейс IWindowBehavioursRegister <see cref="IWindowBehavioursRegister"/>
        /// </summary>
        /// <param name="diContainer"></param>
        public WindowBehavioursRegister(DiContainer diContainer)
        {
            _extendedRegisters = diContainer.ResolveAll<IWindowBehavioursRegister>();
        }
        
        /// <summary>
        /// возвращаем объект класса, хранящий тип поведения
        /// </summary>
        /// <param name="key">ключ типа команды</param>
        /// <returns>объект класса, хранящий тип команды <see cref="ComponentRegisterEntry"/></returns>
        public ComponentRegisterEntry GetEntry(string key)
        {
            foreach (var register in _extendedRegisters)
            {
                register.EntriesExtended.TryGetValue(key, out var entryExt);
                if(entryExt != null)
                    return entryExt;
            }
            
            _behavioursEntries.TryGetValue(key, out var entry);
            
            if (entry == null)
                Debug.LogException(new Exception($"Ключ команды {key} не найден. {this}"));

            return entry;
        }
    }
}