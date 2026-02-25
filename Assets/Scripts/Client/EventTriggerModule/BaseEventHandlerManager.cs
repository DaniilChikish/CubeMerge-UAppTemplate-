using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UApp.Client.Controllers.Triggers.Signals;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UniRx;

namespace UApp.Client.Controllers.Triggers
{
    public abstract class BaseEventHandlerManager : BaseAsyncBootable
    {
        protected IMainConfig mainConfig;
        protected IRuntimeModelProvider privateModelProvider;
        protected IPublicModelProvider publicModelProvider;
        protected override List<Type> Dependencies => new List<Type> { typeof(IRuntimeModelProvider), typeof(IPublicModelProvider) };


        public BaseEventHandlerManager(IMainConfig mainConfig, IRuntimeModelProvider privateModelProvider, IPublicModelProvider publicModelProvider) : base()
        {
            this.mainConfig = mainConfig;
            this.privateModelProvider = privateModelProvider;
            this.publicModelProvider = publicModelProvider;
        }

        public override async UniTask InitializeAsync()
        {
            //Подписаться на levelup
            MessageBroker.Default.Receive<SetupTriggerLayerSignal>().Subscribe(OnSetupLayerSignal).AddTo(disposables);
            //Подписываемся на срабатывания триггера
            MessageBroker.Default.Receive<GameEventSignal>().Subscribe(OnGameEventSignal).AddTo(disposables);
            //виклик ініціалізації тригерів нульового рівня (безумовні)
            OnSetupLayerSignal(new SetupTriggerLayerSignal(0));
        }

        /// <summary>
        /// Хендлер для сигнала SetupTriggerLayerSignal. 
        /// По сигналу получаем все триггеры на уровне и активируем их.
        /// </summary>
        /// <param name="signal"></param>
        protected abstract void OnSetupLayerSignal(SetupTriggerLayerSignal signal);

        protected virtual void OnGameEventSignal(GameEventSignal signal)
        {
            if (mainConfig.DebugOptions.ExtendedLogEvents)
                Log(signal.ToString(), "#a0a0a0");
            OnEvent(signal.Eventname, signal.GetAll());
        }

        protected abstract void OnEvent(string eventname, Dictionary<EventParams, object> dictionary);
    }
}
