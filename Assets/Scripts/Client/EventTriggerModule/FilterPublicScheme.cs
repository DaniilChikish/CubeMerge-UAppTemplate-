using UApp.Core.Main.Signals;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UApp.Client.Controllers.Triggers
{
    [Serializable]
    public class FilterPublicScheme
    {
        public string name;
        public string value;
        public override string ToString()
        {
            return $"[name: {name}, value: {value}]";
        }
    }

    /// <summary>
    /// Расширение для сравнения фильтра игрового события с фильтром условия триггера, квеста или подобной механики
    /// </summary>
    public static class FilterExtension
    {
        /// <summary>
        /// Проверка удовлетворяет ли переданый набор параметров даному фильтру
        /// Удовлетворяет в том случает если все значения фильтра содержатся в словаре параметров
        /// </summary>
        /// <param name="data">Фильтр</param>
        /// <param name="compared">Словарь параметров</param>
        /// <returns></returns>
        public static bool Satisfy(this List<FilterPublicScheme> data, IDictionary<string, string> compared)
        {
            if (data == null)
            {
                Debug.LogError($"Data is null.");
                return false;
            }

            if (data.Count == 0)
            {
                return true;
            }

            foreach (var item in data)
            {
                if (!compared.ContainsKey(item.name) || item.value.ToLower() != compared[item.name].ToLower())
                {
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// Проверка удовлетворяет ли переданый набор параметров даному фильтру
        /// Удовлетворяет в том случает если все значения фильтра содержатся в списку параметров
        /// /// </summary>
        /// <param name="data">Фильтр</param>
        /// <param name="compared">Словарь параметров</param>
        /// <returns></returns>
        public static bool Satisfy(this List<FilterPublicScheme> data, IDictionary<EventParams, object> compared)
        {
            if (data == null)
            {
                Debug.LogError($"Data is null.");
                return false;
            }

            if (data.Count == 0)
            {
                return true;
            }

            if (compared == null || compared.Count == 0)
            {
                return false;
            }

            foreach (var item in data)
            {
                if (!compared.Any(x => x.Key.ToString().ToLower().Equals(item.name.ToLower()) && x.Value.ToString().ToLower().Equals(item.value.ToLower())))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
