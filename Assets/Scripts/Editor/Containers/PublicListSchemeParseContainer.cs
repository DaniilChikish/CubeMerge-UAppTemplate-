using UApp.Core.DataModels.Public.Schemes;
using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

namespace UApp.Editor.Containers
{
    internal abstract class PublicListSchemeParseContainer<TContainer, TItem> : BasePublicSchemeParseContainer<TContainer> where TContainer : class, IPublicScheme, IList<TItem>, new()
    {
        /// <summary>
        /// Сохраняемые данные
        /// </summary>
        [SerializeField] protected List<TItem> _content = new List<TItem>();

        [Button]
        protected override void WriteToAdrressables()
        {
            if (_content != null)
            {
                var container = new TContainer();
                foreach (var item in _content)
                {
                    container.Add(item);
                }
                SerializeContainer(container);
            }
        }
    }
}