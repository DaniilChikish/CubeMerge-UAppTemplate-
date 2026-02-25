using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UApp.Core.DataModels.Public.Schemes;

namespace UApp.Client.DataModels.Public.Scheme
{
    public class CurrencysPublicScheme : Dictionary<string, CurrencyPublicItem>, IPublicScheme
    {
        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            foreach (var entry in this)
                entry.Value.SetID(entry.Key);
        }
    }

    [Serializable]
    public class CurrencyPublicItem : BaseStockablePublicItem, IPublicScheme
    {
        [JsonIgnore]
        public CurrencyType Type
        {
            get
            {
                if (Enum.TryParse(type, true, out CurrencyType result))
                    return result;
                else return CurrencyType.Common;
            }
        }
        [JsonIgnore]
        public bool IsReal => IsRealType(Type); 
   
        /// <summary>
        /// Является ли даный тип типом вещественных итемов
        /// Отфильтровывает из модели специальные итемы
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsRealType(CurrencyType type)
        {
            return type == CurrencyType.Feed;
        } 

        public override string ToString()
        {
            return $"[Id: {ID}, Type: {Type}]";
        }
    }

    public enum CurrencyType {Common, Hard, Booster, Feed, Skin, Avatar, Collectables, ElementalSphere, Totem }
}