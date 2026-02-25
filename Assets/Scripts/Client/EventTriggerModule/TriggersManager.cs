using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using UApp.Client.Controllers.Triggers.Signals;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UniRx;
using Utility;

namespace UApp.Client.Controllers.Triggers
{
    /// <summary>
    /// Менеджер триггеров. При получении нового уровня активирует триггеры этого уровня и следит за их исполнением, для этого ловит тригеррные сигналы 
    /// <see cref="TriggerSignal"/>.
    /// </summary>
    public class TriggersManager : BaseEventHandlerManager
    {
        private TriggersModel _triggersModel;
        private TriggersPublicModel _triggersPublicModel;

        public TriggersManager(IMainConfig mainConfig, IRuntimeModelProvider privateModelProvider, IPublicModelProvider publicModelProvider) : base(mainConfig, privateModelProvider, publicModelProvider)
        {
        }

        /// <summary>
        /// Автоматичкеская нициализация менеджера. Подписываемся на сигнал LevelUpSignal, 
        /// чтобы при получении нового уровня добавлять к исполнению новые триггеры.
        /// </summary>
        public async override UniTask InitializeAsync()
        {
            _triggersModel = privateModelProvider.Get<TriggersModel>();
            _triggersPublicModel = publicModelProvider.Get<TriggersPublicModel>();
            await UniTask.WaitUntil(_triggersModel.IsInitialized);
            ActualizeTriggers();
            await base.InitializeAsync();

            if (!_triggersModel.Activated)
            {
                //так как сигнал на получения 1 левела не приходит имитируем его
                OnSetupLayerSignal(new SetupTriggerLayerSignal(1));
                _triggersModel.Activated = true;
            }
        }

        private void ActualizeTriggers()
        {
            var questKeys = _triggersModel.Triggers.Keys.ToList();
            for (int i = _triggersModel.Triggers.Count - 1; i >= 0; i--)
            {
                if (!_triggersPublicModel.Content.ContainsKey(questKeys[i]))
                {
                    _triggersModel.Triggers.Remove(questKeys[i]);
                }
            }
        }
        protected override void OnSetupLayerSignal(SetupTriggerLayerSignal signal)
        {
            var triggers = _triggersPublicModel.GetByLayer(signal.Layer);
            triggers.ForEach(item =>
            {
                if (!_triggersModel.Triggers.ContainsKey(item.Key))
                    _triggersModel.Add(item.Key, item.Value);
            });
        }
        /// <summary>
        /// Пробегаемся по активированным триггерам и проверяем событие из сигнала.
        /// В зависимости от типа функции триггера либо увеличиваем счетчик, либо сравнивает значения. 
        /// Запоминаем изменения, либо переходим на другое состояние, если состояние исполняется.
        /// </summary>
        /// <param name="eventname">идентификатор события, например [entityType_entityAction] field_gathering, farm_feeeding</param>
        /// <param name="filter">дополнительный фильтр, может быть пустым, например, при посадке грядки отсылается событие field_plant, а фильтр corn, что именно посадили.</param>
        /// <param name="value">значение, может быть накопительным, например, в условиях собери 10 грядок, либо сравнительным, например, получи 10 уровень.</param>
        protected override void OnEvent(string eventname, Dictionary<EventParams, object> eventparams)
        {
            var buffer = _triggersModel.Triggers.Clone(); //клонируем в буффер поскольку далее триггеры из модели _triggersModel.Triggers могут удаляться
            foreach (var item in buffer)
            {
                var triggerId = item.Key;

                var triggerInfo = _triggersPublicModel[triggerId];

                //Если не найден такой триггер в данных админки, то пропускаем
                if (triggerInfo == null)
                {
                    continue;
                }

                if (item.Value.State == TriggerState.INACTIVE && triggerInfo.Activate != null)
                {
                    if (triggerInfo.Activate.IterateCondition(item.Value.ActivateCondition, eventname, eventparams))
                    {
                        item.Value.ActivateCondition.Done = true;
                        item.Value.State = TriggerState.PROCESSING;
                    }
                }
                if (item.Value.State == TriggerState.PROCESSING)
                {
                    if (triggerInfo.Done != null)
                    {
                        if (triggerInfo.Done.IterateCondition(item.Value.DoneCondition, eventname, eventparams))
                        {
                            item.Value.DoneCondition.Done = true;
                            item.Value.State = TriggerState.DONE;

                            MessageBroker.Default.Publish(new InvokeTriggerSignal
                            {
                                Entities = triggerInfo.Payload
                            });
                        }
                    }
                    if (triggerInfo.Close != null && item.Value.State != TriggerState.DONE)
                    {
                        if (triggerInfo.Close.IterateCondition(item.Value.CloseCondition, eventname, eventparams))
                        {
                            item.Value.CloseCondition.Done = true;
                            item.Value.State = TriggerState.CLOSED;
                        }
                    }
                }
            }
            _triggersModel.SetKeyDirty();
        }
    }
}