using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UApp.Core.DataModels.Private.Schemes
{
    public interface IPrivateModelSchemeReadOnly
    {
        void Deserialize(Dictionary<string, object> data);
        Dictionary<string, object> Serialize();
    }
    public interface IPrivateModelScheme : IPrivateModelSchemeReadOnly
    {
        void AddDirtyKey(string key);
        void RemoveDirty(List<string> keys);
        Dictionary<string, object> GetDirtyData();
    }
    /// <summary>
    /// Схема работает в сзязке с моделями <see cref="BasePrivateModel"/>.
    /// Можно делать вложеные схемы
    /// Термин Dirty (Грязный) в данном контексте поля помечаем как грязные что бы отправить на сервер только грязные (измененные) поля
    ///     после подтверждения что сервер получил наши изменения пометку снимаем
    /// </summary>
    public abstract class BasePrivateModelScheme : IPrivateModelScheme
    {
        /// <summary>
        /// Запоминаем по ключу какие поля правили
        /// Нужно для отправки на сервер только измененных полей
        /// </summary>
        protected List<string> DirtyKeys = new List<string>();

        /// <summary>
        /// Пометить поле как измененное
        /// Вызываем в реализации схемы
        /// </summary>
        /// <param name="key">Ключ поля</param>
        public void AddDirtyKey(string key)
        {
            if (DirtyKeys.Contains(key))
                return;
            DirtyKeys.Add(key);
        }

        /// <summary>
        /// Снять пометку грязный с полей
        /// Снимаем после отправки измененных полей на сервер
        /// </summary>
        /// <param name="keys">Ключи с которых убираем пометку</param>
        public void RemoveDirty(List<string> keys)
        {
            DirtyKeys.RemoveAll(keys.Contains);
        }

        /// <summary>
        /// Получить поля которые раньше пометили как грязные для отправки на сервер
        /// </summary>
        /// <returns></returns>
        public virtual Dictionary<string, object> GetDirtyData()
        {
            var data = Serialize();
            data = data.Where(item => DirtyKeys.Contains(item.Key))
                .ToDictionary(k => k.Key, v => v.Value);
            return data;
        }

        /// <summary>
        /// Конвертировать схему в словарь
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, object> Serialize()
        {
            var data = SerializeProperties();
            return data;
        }

        /// <summary>
        /// Десериализовать словарь в схему
        /// </summary>
        /// <param name="data"></param>
        public void Deserialize(Dictionary<string, object> data)
        {
            DeserializeProperties(data);

            DirtyKeys = GetValue<List<string>>("DirtyKeys", data) ?? new List<string>();
        }

        /// <summary>
        /// Сереализируем поля наследников схемы
        /// </summary>
        /// <returns></returns>
        protected abstract Dictionary<string, object> SerializeProperties();

        /// <summary>
        /// Десериализируем поля наследников
        /// </summary>
        /// <param name="data"></param>
        protected abstract void DeserializeProperties(Dictionary<string, object> data);

        /// <summary>
        /// Получить значение из словаря
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        protected T GetValue<T>(string key, IDictionary<string, object> data)
        {
            if (data == null)
            {
                Debug.LogError($"Data is null. {GetType()}");
                return default;
            }

            if (!data.TryGetValue(key, out var obj)) return default;

            if (obj == null)
                return default;

            if (obj is JObject jObject)
            {
                return jObject.ToObject<T>();
            }

            if (obj is JArray jArray)
            {
                return jArray.ToObject<T>();
            }

            return (T) Convert.ChangeType(obj, typeof(T));
        }
    }
}