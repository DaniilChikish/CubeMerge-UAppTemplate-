using System.Collections.Generic;
using UApp.Core.DataModels.Private;

namespace UApp.Client.Controllers.Triggers
{
    /// <summary>
    /// Стан тригера.
    /// </summary>
    public enum TriggerState
    {
        /// <summary>
        /// Стан, за якого тригер очікує виконання події на активацію
        /// </summary>
        INACTIVE,

        /// <summary>
        /// Стан, у якому тригер очікує подію спрацьовування
        /// </summary>
        PROCESSING,

        /// <summary>
        /// Стан, у якому тригер вважається виконаним.
        /// </summary>
        DONE,

        /// <summary>
        /// Стан, у якому тригер вважається закритим без спрацьовування.
        /// </summary>
        CLOSED,

        /// <summary>
        /// Невідомий стан тригера призначається у випадках, коли виникає помилка.
        /// </summary>
        UNDEFINED
    };

    /// <summary>
    /// Модель триггеров. Хранит в себе запущенные в работу триггеры. 
    /// Триггеры имеют состояние <see cref="TriggerState"/>, в состояние триггер переходит последовательно,
    /// сначала триггер находится в состоянии Activate, если данных для Activate состояния нет, 
    /// то триггер автоматически устанавливается в Open и точно также, если данных нет для Open, 
    /// то триггер устанавливается в состояние Close.
    /// </summary>
    public class TriggersModel : BaseRuntimeModel<TriggersScheme>
    {       
        public override string DataName => "triggers";
        /// <summary>
        /// Данные триггеров: 
        /// ключ - идентификатор триггера
        /// значение - TriggerPrivateItem, состоящее из состояния триггера и словаря условий, которые отслеживаются в данный момент
        /// </summary>
        public Dictionary<int, TriggerPrivateItem> Triggers => Data.Triggers;

        /// <summary>
        /// Значення за замовчуванням ініціалізовані
        /// </summary>
        public bool Activated
        {
            get => Data.Activated;
            set
            {
                Data.Activated = value;
                SetKeyDirty("Initialized");
            }
        }

        //
        private TriggerPrivateItem CreateScheme(int triggerId, TriggerPublicScheme triggerInfo)
        {
            TriggerPrivateItem output = new TriggerPrivateItem();
            output.ID = triggerId;
            output.ActivateCondition = CreateConditionScheme(triggerInfo.Activate);
            output.DoneCondition = CreateConditionScheme(triggerInfo.Done);
            output.CloseCondition = CreateConditionScheme(triggerInfo.Close);
            return output;
        }

        private TriggerConditionPrivateValue CreateConditionScheme(ITriggerCondition condition)
        {
            if (condition != null && condition.IsNotEmpty)
            {
                var output = new TriggerConditionPrivateValue();
                output.ID = condition.ID;
                if (condition is TriggerConditionArray array)
                {
                    var subArray = new List<TriggerConditionPrivateValue>();
                    foreach (var item in array.Conditions)
                    {
                        var newscheme = CreateConditionScheme(item);
                        if (newscheme != null)
                            subArray.Add(newscheme);
                    }
                    output.SubArray = subArray;
                }
                return output;
            }
            else { return null; }
        }

        /// <summary>
        /// Активирует триггер. 
        /// Метод используется при получении нового уровня, когда нужно добавить новые триггеры для отслеживания, 
        /// либо точечно, когжа надо добавить триггер в том числе который ранее уже выполнялся (рииспользовать)
        /// Если триггер уже добавляли, но еще не исполнили полностью, то добавить такой же триггер нельзя.
        /// </summary>
        /// <param name="triggerId">идентификатор триггера из GameData</param>
        /// <param name="triggerInfo">информация по триггеру из GameData</param>
        public void Add(int triggerId, TriggerPublicScheme triggerInfo)
        {
            if (!Data.Triggers.ContainsKey(triggerId))
            {
                var newitem = CreateScheme(triggerId, triggerInfo);
                if (newitem.ActivateCondition != null)
                {
                    newitem.State = TriggerState.INACTIVE;
                }
                else if (newitem.DoneCondition != null)
                {
                    newitem.State = TriggerState.PROCESSING;
                }
                else
                {
                    LogError($"Invalid Trigger {triggerId}! Has no done condition!");
                }
                Data.Triggers.Add(triggerId, newitem);

                SetKeyDirty("Triggers");
            }
        }

        public void SetKeyDirty()
        {
            SetKeyDirty("Triggers");
        }

        /// <summary>
        /// Удаление триггера из модели (сохранки)
        /// </summary>
        /// <param name="triggerId">Идентификатор триггера</param>
        public void Remove(int triggerId)
        {
            if (Data.Triggers.ContainsKey(triggerId))
            {
                Data.Triggers.Remove(triggerId);
                SetKeyDirty("Triggers");
            }
        }


    }
}