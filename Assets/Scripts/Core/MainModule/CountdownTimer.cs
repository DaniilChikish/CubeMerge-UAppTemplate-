using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using System;
using System.Collections.Generic;
using UniRx;
using Zenject;

namespace UApp.Core.Main
{
    /// <summary>
    /// Таймер обратного отсчета времени, например крафта.
    /// Для одного отсчета один экземпляр.
    /// Таймер запускается в конструкторе.
    /// Время работы таймера считаем от времени старта.
    /// Время окончания таймера это время старта + длительность
    /// Таймер можно остановить принудительно <see cref="Stop"/>. Остановленный таймер заново запустить нельзя
    /// Таймер можно ускорить(уменьшить длительность) <see cref="UpdateDuration"/>
    /// Для удобного запуска(создания) есть метод CreateCountdownTimer в TimeManager.
    /// </summary>
    public class CountdownTimer : IDisposable
    {
        private readonly ITimeManager _timeManager;

        private event Action Finish;

        private long _finishTime;
        private int _duration;
        private ICollection<IDisposable> _disposeble = new List<IDisposable>();

        public long StartTime { get; private set; }
        public bool IsPlaying { get; private set; }
        public ReactiveProperty<long> TimeLeft { get; private set; } = new();
        public ReactiveProperty<float> Progress { get; private set; } = new();
        /// <summary>
        /// Создать и запустить таймер обратного отсчета
        /// </summary>
        /// <param name="timeManager"></param>
        /// <param name="startTime">Время старта таймера. (прим. время запуска крафта)</param>
        /// <param name="duration">Длительность таймера. (прим. время изготовления крафта)</param>
        /// <param name="finishCallback">Коллбек срабатывает когда таймер закончил свою работу. Досчитал до 0</param>
        public CountdownTimer(ITimeManager timeManager, long startTime, int duration, Action finishCallback)
        {
            _timeManager = timeManager;
            StartTime = startTime;
            _duration = duration;
            _finishTime = startTime + duration;
            Finish += finishCallback;

            MessageBroker.Default.Receive<EverySecondSignal>().Subscribe(OnEverySecondSignal).AddTo(_disposeble);
            IsPlaying = true;

            Calculate();
        }

        /// <summary>
        /// Перезапускает таймер. Все подписки на OnTick OnFinish OnProgress остаются актуальны.
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="duration"></param>
        public void Restart(int startTime, int duration)
        {
            StartTime = startTime;
            _duration = duration;
            _finishTime = startTime + duration;

            if (!IsPlaying)
            {
                IsPlaying = true;
            }
            
            Calculate();
        }

        /// <summary>
        /// Изменить длительность таймера, например при ускорении
        /// </summary>
        /// <param name="duration">Длительность таймера. Отсчет идет от времени старта</param>
        public void UpdateDuration(int duration)
        {
            _duration = duration;
            _finishTime = StartTime + duration;
        }

        private void Calculate()
        {
            var timeleft = _finishTime - _timeManager.CurrentTime;
            TimeLeft.Value = timeleft < 0 ? 0 : timeleft;

            Progress.Value = (_duration - TimeLeft.Value) / (float) _duration;
        }

        private void OnEverySecondSignal(EverySecondSignal signal)
        {
            OnEverySecond();
        }
        private void OnEverySecond()
        {
            Calculate();

            if (TimeLeft.Value <= 0)
            {
                Stop();
                Finish?.Invoke();
            }
        }

        /// <summary>
        /// Остановить таймер
        /// </summary>
        public void Stop()
        {
            Dispose();
        }

        public void Dispose()
        {
            IsPlaying = false;
            foreach (var item in _disposeble)
            {
                item.Dispose();
            }
            _disposeble.Clear();
        }
    }
}