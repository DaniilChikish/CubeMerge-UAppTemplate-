using UApp.Core.DataModels.Private.Schemes;
using System;
using System.Collections.Generic;

namespace UApp.Client.Controllers.Triggers
{
    /// <summary>
    /// Схема триггеров для приватных данных
    /// </summary>
    [Serializable]
    public class TriggersScheme : BasePrivateModelScheme
    {
        /// <summary>
        /// Словарь триггеров, ключ - идентификатор, значение - сохраненные данные по срабатыванию условий состояния триггера
        /// </summary>
        public Dictionary<int, TriggerPrivateItem> Triggers = new Dictionary<int, TriggerPrivateItem>();

        public bool Activated;

        protected override Dictionary<string, object> SerializeProperties()
        {
            return new Dictionary<string, object>
            {
                ["Triggers"] = Triggers,
                ["Activated"] = Activated
            };
        }

        protected override void DeserializeProperties(Dictionary<string, object> data)
        {
            Triggers = GetValue<Dictionary<int, TriggerPrivateItem>>("Triggers", data);
            Activated = GetValue<bool>("Activated", data);
        }
    }


    [Serializable]
    public class TriggerPrivateItem
    {
        public int ID;
        //Текущее состояние триггера
        public TriggerState State;
        //состояния условий триггера
        public TriggerConditionPrivateValue ActivateCondition;
        public TriggerConditionPrivateValue DoneCondition;
        public TriggerConditionPrivateValue CloseCondition;
    }

    [Serializable]
    public class TriggerConditionPrivateValue
    {
        public int ID;
        //Значние условия, ннапример, при накапливании значений (собери 10 грядок) 
        public int Value = 0;
        //Флаг, что нужное кол-во в Value уже достигнуто. 
        public bool Done = false;
        public List<TriggerConditionPrivateValue> SubArray;
    }
}