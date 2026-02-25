using Cysharp.Threading.Tasks;
using UApp.Client.Controllers.Triggers.CSA.Interfaces;
using UApp.Client.Controllers.Triggers.Signals;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UApp.Core.Main.Signals;
using System;
using System.Collections.Generic;
using UniRx;
using Zenject;

namespace UApp.Client.Controllers.Triggers.CSA
{
    /// <summary>
    /// Менеджер комплексного анализа
    /// Класс обеспечивающий работу блоков комплексного анализа
    /// Кажждый блок анализа активируется по триггеру или является активным по умолчанию
    /// После активации блок начинает работу. Условие деактивации блок определяет самостоятельно(как правило после срабатывания)
    /// Деактивироваться блок может навсегда или временно до момента следующего срабатывания триггера активации.
    /// </summary>
    public class ComplexAnalysisManager : BaseAsyncBootable
    {
        private DiContainer _diContainer;
        private IRuntimeModelProvider _privateModelProvider;
        private IPublicModelProvider _publicModelProvider;
        private IComplexAnalysisBlockRegister _register;
        private ComplexAnalysisPrivateModel data;
        private ComplexAnalysisPublicModel model;
        private Dictionary<int, IComplexAnalysisBlock> _analysisBlocks = new Dictionary<int, IComplexAnalysisBlock>();

        //protected override List<Type> Dependencies => new List<Type> {typeof(SyncManager)};
        public ComplexAnalysisManager(DiContainer diContainer, IRuntimeModelProvider privateModelProvider, IPublicModelProvider publicModelProvider, IComplexAnalysisBlockRegister register) : base()
        {
            _diContainer = diContainer;
            _privateModelProvider = privateModelProvider;
            _publicModelProvider = publicModelProvider;
            _register = register;
        }
        public override async UniTask InitializeAsync()
        {
            data = _privateModelProvider.Get<ComplexAnalysisPrivateModel>();
            model = _publicModelProvider.Get<ComplexAnalysisPublicModel>();
            MessageBroker.Default.Receive<InvokeTriggerSignal>().Subscribe(OnInvokeTrigger).AddTo(disposables);
            MessageBroker.Default.Receive<GameStartedSignal>().Subscribe(OnGameStarted).AddTo(disposables);

            CleanDeprecatedTriggers();
        }

        private void CleanDeprecatedTriggers()
        {
            foreach (var item in data.ToList())
            {
                if (!model.Content.ContainsKey(item.Key))
                    data.Delete(item.Key);
            }
        }

        /// <summary>
        /// Запуск диалога по триггеру
        /// </summary>
        /// <param name="signal"></param>
        private void OnInvokeTrigger(InvokeTriggerSignal signal)
        {
            foreach (var entity in signal.Entities)
            {
                if (entity.collection == model.DataName && (TriggerState)Enum.Parse(typeof(TriggerState), entity.newState) == TriggerState.PROCESSING)
                {
                    if (int.TryParse(entity.item, out int id) && model.Content.ContainsKey(id) && data.CanActivate(id))
                        ActivateAnalysisBlock(Convert.ToInt32(entity.item));
                }
            }
        }
        private void OnGameStarted(GameStartedSignal signal)
        {
            //проходимся по приватному списку и создаем активированые блоки
            foreach (var item in data.ToList())
            {
                if (item.Value.Activated)
                {
                    var instance = CreateInstance(item.Key);
                    instance?.Run();
                }
            }

            //проходимся по публичному списку и активируем блоки активные по умолчанию
            foreach (var item in model.Content)
            {
                if (!_analysisBlocks.ContainsKey(item.Key) && item.Value.ActivatedByDefault && data.CanActivate(item.Key))
                    ActivateAnalysisBlock(item.Key);
            }
        }
        
        private void ActivateAnalysisBlock(int id)
        {
            data.Activate(id);
            var instance = CreateInstance(id);
            instance?.Run();
            
        }
        
        private IComplexAnalysisBlock CreateInstance(int id)
        {
            var scheme = model.Content[id];
            var entry = _register.GetEntry(scheme.AnalysBlockKey);
            if (entry == null)
                return null;
            
            var instance = (IComplexAnalysisBlock)_diContainer.Instantiate(entry.Type);
            _analysisBlocks.Add(id, instance);
            instance.Initialize(this, id, scheme);
            return instance;
        }

        public void DeactivateBlock(int id, bool permanent)
        {
            data.Deactivate(id, permanent);
            _analysisBlocks.Remove(id);
        }
    }
}
