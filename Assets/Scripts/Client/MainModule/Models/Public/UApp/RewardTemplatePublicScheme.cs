using UApp.Core.DataModels.Public.Schemes;
using NaughtyAttributes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;
using Utility;

namespace UApp.Client.Models.Public.Schemes
{
    /// <summary>
    /// Схема даных рецептов наград сундуков
    /// </summary>
    [Serializable]
    public class RewardTemplatePublicScheme : List<RewardTemplateItem>, IPublicScheme
    {

    }

    /// <summary>
    /// Рецепт награды сундука
    /// </summary>
    [Serializable]
    public class RewardTemplateItem : IPublicScheme
    {
        /// <summary>
        /// Идентификатор рецепта
        /// </summary>
        [AllowNesting, SerializeField, JsonProperty("objectId")]
        public string Id;

        #region Currency reward
        /// <summary>
        /// Предметы которые гарантированно попадут в награду
        /// </summary>
        [Label("Main Items"), AllowNesting, SerializeField, JsonProperty("rawMainItems")]
        private string _rawMainItems;
        [JsonIgnore]
        public List<RandomItemRecipePublicScheme> MainItems { get; private set; }

        /// <summary>
        /// Дополнительные предметы которые могут попасть в награду
        /// </summary>
        [Label("Custom Items"), AllowNesting, SerializeField, JsonProperty("rawRandomItems")]
        private string _rawRandomItems;
        [JsonIgnore]
        public List<RandomItemRecipePublicScheme> RandomItems { get; private set; }

        [JsonProperty]
        public float DefaultScaleFactor = 1;

        [Label("Items Scale Factor"), AllowNesting, SerializeField, JsonProperty("rawItemsScaleFactor")]
        private string _rawItemsScaleFactor;
        [JsonIgnore]
        public List<KeyValuePair<string, float>> ItemsScaleFactor { get; private set; }

        [JsonProperty]
        public int ScaleLevelFrequency = 1;

        [Label("Elements Drop Rate"), AllowNesting, SerializeField, JsonProperty("rawElementsDropRate")]
        private string _rawElementsDropRate;
        [JsonIgnore]
        public List<int> ElementsDropRate { get; private set; }
        #endregion

        #region Stuff reward

        /// <summary>
        /// Предметы которые гарантированно попадут в награду
        /// </summary>
        [Label("Stuff"), AllowNesting, SerializeField, JsonProperty("rawStuffTemplates")]
        private string _rawStuffTemplates;
        [JsonIgnore]
        public List<StuffGenerationTemplate> StuffTemplates { get; private set; }

        #endregion

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (!string.IsNullOrEmpty(_rawMainItems))
            {
                var items = this._rawMainItems.Split(',');
                MainItems = new List<RandomItemRecipePublicScheme>();
                foreach (var item in items)
                {
                    MainItems.Add(new RandomItemRecipePublicScheme(item));
                }
            }

            if (!string.IsNullOrEmpty(_rawRandomItems))
            {
                var items = this._rawRandomItems.Split(',');
                RandomItems = new List<RandomItemRecipePublicScheme>();
                foreach (var item in items)
                {
                    RandomItems.Add(new RandomItemRecipePublicScheme(item));
                }
            }

            ItemsScaleFactor = RawDataConverter.ToStringFloatPairs(this._rawItemsScaleFactor);
            ElementsDropRate = RawDataConverter.ToIntList(this._rawElementsDropRate);
            try
            {
                StuffTemplates = ParseStuff(this._rawStuffTemplates);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Reward Template] Stuff template parse fail with {ex.Message}");
            }
            
        }

        private List<StuffGenerationTemplate> ParseStuff(string rawStuffTemplates)
        {
            if (string.IsNullOrEmpty(rawStuffTemplates)) return null;

            var output= new List<StuffGenerationTemplate>();
            var list = rawStuffTemplates.Split(',');
            foreach (var item in list)
            {
                output.Add(new StuffGenerationTemplate(item));
            }
            return output;
        }

        public class StuffGenerationTemplate
        {
            public string Name;
            public string CustomName;
            public int Level;

            public StuffGenerationTemplate(string item)
            {
                var literal = item.Split(':');
                Name = literal[0];
                CustomName = literal[1];
                Level = int.Parse(literal[2]);
            }
        }
    }
}
