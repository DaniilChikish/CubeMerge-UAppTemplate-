using UApp.Core.DataModels.Public.Schemes;
using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;
using Utility;

namespace UApp.Editor.Containers
{
    internal abstract class PublicDictionarySchemeParseContainer<TContainer, TKey, TItem> : BasePublicSchemeParseContainer<TContainer> where TContainer : class, IPublicScheme, IDictionary<TKey, TItem>, new()
    {        
        /// <summary>
        /// Сохраняемые данные
        /// </summary>
        [SerializeField] public SerializableDictionary<TKey, TItem> _content = new SerializableDictionary<TKey, TItem>();

        [Button]
        protected override void WriteToAdrressables()
        {
            if (_content != null)
            {
                var container = new TContainer();
                foreach (var item in _content)
                {
                    container.Add(item.Key, item.Value);
                }
                SerializeContainer(container);
            }
        }
    }
}
