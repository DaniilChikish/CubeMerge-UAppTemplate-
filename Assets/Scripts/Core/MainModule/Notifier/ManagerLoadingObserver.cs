using System.Collections.Generic;
using System;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UniRx;

namespace UApp.Core.Main.Controllers
{
    class ManagerLoadingObserver : IDisposable
    {
        private IObservableManager _obsevable;
        protected List<IDisposable> disposables = new List<IDisposable>();

        /// <summary>
        /// Создание наблюдателя и отправка сигнала о начале загрузки.
        /// </summary>
        /// <param name="signalBus"></param>
        /// <param name="register"></param>
        public ManagerLoadingObserver(IObservableManager obsevable)
        {
            this._obsevable = obsevable;
            MessageBroker.Default.Receive<GetLoadingStatusCallBackSignal>().Subscribe(OnGetStatusCallback).AddTo(disposables);
            MessageBroker.Default.Publish(new LoadingScreenSetActiveSignal(true));
        }

        /// <summary>
        /// Обработка запроса на получение текущего статуса загрузки.
        /// Статус возвращается через колбек внутри сигнала запроса. 
        /// Отправитель запроса должен руководствоваться собственной логикой касательно частоты отправки запроса и обработки ответа.
        /// </summary>
        /// <param name="signal"></param>
        private void OnGetStatusCallback(GetLoadingStatusCallBackSignal signal)
        {
            signal.Callback.Invoke(CalculateStatus());
        }

        /// <summary>
        /// Вычисление прогресса загрузки. Возвращает число [0 - 1].
        /// Суммируется общее время всех менеджеров, и текущий прогресс загрузки всех менеджеров, возвращается их процентное сотношение.
        /// </summary>
        /// <returns></returns>
        private float CalculateStatus()
        {
            return _obsevable.GetLoadingProgress();
        }

        /// <summary>
        /// Отправка сигнала о том что все менеджеры загружены.
        /// </summary>
        internal void OnLoadingComplete()
        {
            MessageBroker.Default.Publish(new LoadingScreenSetActiveSignal(false));
        }
        public virtual void Dispose()
        {
            foreach (var entry in disposables)
            {
                entry.Dispose();
            }
            disposables.Clear();
        }
    }
}
