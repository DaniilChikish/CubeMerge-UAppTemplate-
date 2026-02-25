using UApp.Core.Main.Signals;
using UApp.Core.MainModule.Invoker;
using System.Collections.Generic;
using UnityEngine;
using System;
using UniRx;

namespace UApp.Core.Main.Notifiers
{
    /// <summary>
    /// Класс для наблюдения за процессом загрузки и отправки сигналов о ее начале/окончании
    /// </summary>
    class LoadingStatusObserver: IDisposable
    {
        private List<BootRegisteredType> _register;
        protected List<IDisposable> disposables = new List<IDisposable>();

        /// <summary>
        /// Создание наблюдателя и отправка сигнала о начале загрузки.
        /// </summary>
        /// <param name="signalBus"></param>
        /// <param name="register"></param>
        public LoadingStatusObserver(List<BootRegisteredType> register)
        {
            this._register = register;
            MessageBroker.Default.Receive<GetLoadingStatusCallBackSignal>().Subscribe(OnGetStatusCallback).AddTo(disposables);
            MessageBroker.Default.Publish(new LoadingScreenSetActiveSignal(true) { Instantly = true });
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
            float fullWeight = 0;
            float completed = 0;
            foreach (var item in _register)
            {
                fullWeight += item.LoadingWeight;
                switch (item.BootState)
                {
                    case BootState.Wait:
                        {
                            break;
                        }
                    case BootState.Initializing:
                        {
                            completed += item.TypeRef.GetLoadingProgress() * item.LoadingWeight;
                            break;
                        }
                    case BootState.Initialized:
                        {
                            completed += item.LoadingWeight;
                            break;
                        }
                    case BootState.Error:
                        {
                            completed += item.LoadingWeight;
                            break;
                        }
                }
            }
            return (completed / fullWeight);
        }

        /// <summary>
        /// Отправка сигнала о том что все менеджеры загружены.
        /// </summary>
        public void OnLoadingComplete()
        {
            Debug.Log("All bootable items initiated");
            MessageBroker.Default.Publish(new LoadingScreenSetActiveSignal(false));
        }
        public void Dispose()
        {
            foreach (var entry in disposables)
            {
                entry.Dispose();
            }
            disposables.Clear();
        }
    }
}
