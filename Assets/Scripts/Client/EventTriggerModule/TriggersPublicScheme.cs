using UApp.Core.DataModels.Public.Schemes;
using UApp.Core.Main.Signals;
using NaughtyAttributes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using UnityEngine;
using Zenject;

namespace UApp.Client.Controllers.Triggers
{
    /// <summary>
    /// Схема содержит информацию о триггерах
    /// </summary>
    public class TriggersPublicScheme : Dictionary<int, TriggerPublicScheme>, IPublicScheme
    {

    }

    [Serializable]
    public class TriggerPublicScheme
    {
        /// <summary>
        /// Ссылки на сущности, которые надо активировать, при выполнении какого-либо условия
        /// </summary>
        [SerializeField, JsonProperty("payload"), AllowNesting]
        private List<TriggerPayload> _payload;
        [JsonIgnore]
        public List<TriggerPayload> Payload => _payload;
        /// <summary>
        /// Условие триггера на активацию
        /// </summary>
        [SerializeField, JsonProperty("activate"), AllowNesting]
        private SerializibleTriggerArray _activate;
        [JsonIgnore]
        public ITriggerCondition Activate {  get; private set; }
        /// <summary>
        /// Условие триггера на срабатывание
        /// </summary>
        [SerializeField, JsonProperty("triggered"), AllowNesting]
        private SerializibleTriggerArray _triggered;
        [JsonIgnore]
        public ITriggerCondition Done { get; private set; }
        /// <summary>
        /// Условие триггера на закрытие
        /// </summary>
        [SerializeField, JsonProperty("close"), AllowNesting]
        private SerializibleTriggerArray _close;
        [JsonIgnore]
        public ITriggerCondition Close { get; private set; }
        /// <summary>
        /// Уровень, на котором начнет работать триггер
        /// </summary>
        [JsonProperty]
        public int Level;

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            if (_activate != null)
                Activate = _activate.Reformat();
            else
                Activate = null;

            if (_triggered != null)
                Done = _triggered.Reformat();
            else
                Done = null;

            if (_close != null)
                Close = _close.Reformat();
            else 
                Close = null;
        }

    }

    [Serializable]
    public class SerializibleTriggerArray
    {
        public enum TriggerArrayType { Single, OR, AND }
        //Идентификатор условия
        [JsonProperty("objectId")]
        public int id;
        public TriggerArrayType type;
        //
        public List<SerializibleTriggerArray> subarray;
        //Название события в формате entityname_actionname, пример: field_plant, building_craft
        [JsonProperty("event")]
        public string eventname;
        //Дополнительный фильтр условия, например, если eventname = field_plant, то фильтр может быть filter = corn
        public List<FilterPublicScheme> filter;

        //Позволяет определить, что конкретно стоит делать со значением: только сравнивать или накапливать и сравнивать. 
        public LogicFunction func;
        //Название параметра
        public string param;
        //Значение для сравнения, например, надо собрать 10 грядок или достичь 15 уровня.
        public string value;
        
        public ITriggerCondition Reformat()
        {
            switch (this.type)
            {
                case TriggerArrayType.OR:
                    {
                        return new ORTriggerConditionArray(this.id, ProcessSubarray(this));
                    }
                case TriggerArrayType.AND:
                    {
                        return new ANDTriggerConditionArray(this.id, ProcessSubarray(this));
                    }
                case TriggerArrayType.Single:
                default:
                    {
                        return new TriggerCondition(this.id, this.eventname, this.filter, this.func, this.param, this.value);
                    }
            }
        }

        private List<ITriggerCondition> ProcessSubarray(SerializibleTriggerArray array)
        {
            var subarray = new List<ITriggerCondition>();
            foreach (var item in array.subarray)
            {
                subarray.Add(item.Reformat());
            }
            return subarray;
        }
    }

    [Serializable]
    public class TriggerPayload
    {
        /// <summary>
        /// Тип сутності
        /// </summary>
        public string collection;
        /// <summary>
        /// Идентифікатор сутності
        /// </summary>
        public string item;
        /// <summary>
        /// Новий стан в який перейде сутність
        /// </summary>
        public string newState;

    }
    public interface ITriggerCondition
    {
        int ID { get; }
        bool IsNotEmpty { get; }
        bool IterateCondition(TriggerConditionPrivateValue triggerScheme, string eventname, Dictionary<EventParams, object> eventparams);
    }
    public abstract class TriggerConditionArray : ITriggerCondition
    {
        public int ID {get;private set;}
        public List<ITriggerCondition> Conditions { get; private set;}
        public bool IsNotEmpty => Conditions.Count > 0;
        internal TriggerConditionArray(int id, List<ITriggerCondition> conditions)
        {
            ID = id;
            Conditions = conditions;
        }
        protected void IterateSubarray(List<TriggerConditionPrivateValue> array, string eventname, Dictionary<EventParams, object> eventparams)
        {
            for (int i = 0; i < Conditions.Count; i++)
            {
                if (Conditions[i].IterateCondition(array[i], eventname, eventparams))
                {
                    array[i].Done = true;
                }
            }
        }
        public abstract bool IterateCondition(TriggerConditionPrivateValue triggerScheme, string eventname, Dictionary<EventParams, object> eventparams);
    }
    public class ANDTriggerConditionArray : TriggerConditionArray
    {
        internal ANDTriggerConditionArray(int id, List<ITriggerCondition> conditions) : base(id, conditions)
        {
        }
        public override bool IterateCondition(TriggerConditionPrivateValue triggerScheme, string eventname, Dictionary<EventParams, object> eventparams)
        {
            IterateSubarray (triggerScheme.SubArray, eventname, eventparams);
            return triggerScheme.SubArray.All(x => x.Done);
        }
    }
    public class ORTriggerConditionArray : TriggerConditionArray
    {
        internal ORTriggerConditionArray(int id, List<ITriggerCondition> conditions) : base(id, conditions)
        {
        }
        public override bool IterateCondition(TriggerConditionPrivateValue triggerScheme, string eventname, Dictionary<EventParams, object> eventparams)
        {
            IterateSubarray(triggerScheme.SubArray, eventname, eventparams);
            return triggerScheme.SubArray.Any(x => x.Done);
        }
    }
    public class TriggerCondition : ITriggerCondition
    {
        /// <summary>
        /// Идентификатор условия
        /// </summary>
        public int ID { get; private set;}
        /// <summary>
        /// Название события в формате entityname_actionname, пример: field_plant, building_craft
        /// </summary>
        public string Eventname { get; private set; }
        /// <summary>
        /// Дополнительный фильтр условия, например, если eventname = field_plant, то фильтр может быть filter = corn
        /// </summary>
        public List<FilterPublicScheme> Filter { get; private set; }
        /// <summary>
        /// Значение для сравнения, например, надо собрать 10 грядок или достичь 15 уровня.
        /// </summary>
        public string Value { get; private set; }
        /// <summary>
        /// Позволяет определить, что конкретно стоит делать со значением: только сравнивать или накапливать и сравнивать. 
        /// </summary>
        public LogicFunction Func { get; private set; }
        /// <summary>
        /// Название параметра
        /// </summary>
        public string Param { get; private set; }

        public bool IsNotEmpty => !string.IsNullOrEmpty(Eventname);
        public TriggerCondition(int id, string eventname, List<FilterPublicScheme> filters, LogicFunction func, string param, string value)
        {
            ID = id;
            Eventname = eventname;
            Filter = filters;
            Value = value;
            Func = func;
            Param = param;
        }

        /// <summary>
        /// Проверяем исполнения условий. Если условие накопительное, то увеличиваем счетчик и сохраняем триггер.
        /// Если все условия данного состояния исполнены, то данное состояние считается исполненным. 
        /// В таком случае триггер пытается перейти на одно из следующих состояний 
        /// или удаляется, если все возможные состояния исполнены.
        /// * Посылается сигнал InvokeTriggerSignal для сущностей, которые зависят от данного триггера.
        /// </summary>
        /// <param name="triggerId"></param>
        /// <param name="items"></param>
        /// <param name="state"></param>
        /// <param name="eventname"></param>
        public bool IterateCondition(TriggerConditionPrivateValue triggerState, string eventname, Dictionary<EventParams, object> eventparams)
        {
            //Проверяем совпадение события
            if (this.Eventname != eventname)
                return false;
            //Для событий с параметрами проверяем совпадение фильтра, если он указан
            if (this.Filter != null && !this.Filter.Satisfy(eventparams))
                return false;
            //парсим наш тип параметра
            Enum.TryParse<EventParams>(this.Param, true, out var eventParamName);
            //если тип параметра не указан условие выполняется
            if (eventParamName == EventParams.none)
            {
                return true;
            }

            object eventParam;
            if (eventParamName == EventParams.Amount && !eventparams.ContainsKey(eventParamName))
                eventParam = 1;
            else if (eventparams.ContainsKey(eventParamName))
                eventParam = eventparams[eventParamName];
			else
                return false;
            if (this.Func == LogicFunction.EQUAL)
            {
                if (eventParam is int intParam)
                {
                    if (intParam == Convert.ToInt32(this.Value))
                    {
                        return true;
                    }
                }
                else //если параметр не число, сравниваем как строку
                {
                    if (Convert.ToString(eventParam).ToLower() == Convert.ToString(this.Value).ToLower())
                    {
                        return true;
                    }
                }
            }
            else if (this.Func == LogicFunction.MOREOREQUAL)
            {
                if (eventParam is int intParam)
                {
                    if (intParam >= Convert.ToInt32(this.Value))
                    {
                        return true;
                    }
                }
                else //если параметр не число, проверяем подстроку в строке
                {
                    if (Convert.ToString(eventParam).ToLower().Contains(Convert.ToString(this.Value).ToLower()))
                    {
                        return true;
                    }
                }
            }
            else if (this.Func == LogicFunction.CUMULATIVE) //Если функция CUMULATIVE, то проверяем сравниваем и дополняем значение, если не хватает, иначе инвокаем триггер
            {
                var increasedValue = triggerState.Value + Convert.ToInt32(eventParam);
                triggerState.Value = increasedValue;

                if (increasedValue >= Convert.ToInt32(this.Value))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
