using UnityEngine;
using System;
using UApp.Core.Main.Interfaces;

namespace UApp.Client.UI.Components
{
    public interface ISpentActionComponent : IMonoBehaviour
    {
        /// <summary>
        /// Вызывает полет материала, который игрок потратил
        /// Реализует небольшой полет вверх, что бы игрок увидел, что он потратил текущий материал
        /// Любой объект, который хотим, что бы он летел как потраченый, исполняем с помощью этого интерфейся <see cref="BaseRewardAgentComponent"/>
        /// </summary>
        /// <param name="startPosition">Позиция в мировых координатах, в которых появится награда.</param>
        /// <param name="callback">Колбэк, по прилету в цель.</param>
        void Fly(Vector3 startPosition, Action callback);

        /// <summary>
        /// Инициализирует внешний вид того, что потом полетит.
        /// </summary>
        /// <param name="itemId">Айдишник айтема, который летит. Чтоб достать спрайт и тд.</param>
        /// <param name="count">Количество штук, которые летят</param>
        void Init(string itemId, int count);       
    
    }
}
