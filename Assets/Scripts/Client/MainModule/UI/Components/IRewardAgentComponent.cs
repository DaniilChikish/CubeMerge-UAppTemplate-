using System;
using UApp.Client.CoreMechanic;
using UApp.Core.Main.Interfaces;
using UnityEngine;

namespace UApp.Client.UI.Components
{
    public interface IRewardAgentComponent : IMonoBehaviour
    {
        /// <summary>
        /// Вызывает полет награды в цель.
        /// Реализует перемещение к цели.
        /// Любой объект, который хотим чтоб выпадал как награда, исполняем с помощью этого интерфейся <see cref="BaseRewardAgentComponent"/>
        /// </summary>
        /// <param name="startPosition">Позиция в мировых координатах, в которых появится награда.</param>
        /// <param name="callback">Колбэк, по прилету в цель.</param>
        void Fly(Vector3 startPosition, Action callback);

        /// <summary>
        /// Инициализирует внешний вид того, что потом полетит.
        /// </summary>
        /// <param name="itemId">Айдишник айтема, который летит. Чтоб достать спрайт и тд.</param>
        /// <param name="tupe">Stuff _type. items or units</param>
        /// <param name="count">Количество штук, которые летят</param>
        /// <param name="target">Таргет, куда летит материальчик</param>
        void Init(string itemId, EntryType tupe, int count, IResourceTargetComponent target);
    }
}
