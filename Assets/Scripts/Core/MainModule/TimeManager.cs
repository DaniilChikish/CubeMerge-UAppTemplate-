using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UniRx;
using CodeStage.AntiCheat.ObscuredTypes;
using Utility;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace UApp.Core.Main
{
    /// <summary>
    /// Управляем временем.
    /// </summary>
    public class TimeManager : ITimeManager, IDisposable, IInitializable
    {
        private readonly IMainConfig _mainConfig;
        private bool _tiking = true;
        private ObscuredLong _zeroTime;
        private ObscuredLong _timeDelta;
        private ObscuredLong _checkTime;
        private readonly long CHECK_BORDER = 60 * TimeSpan.TicksPerSecond;
        /// <summary>
        /// Серверное время
        /// </summary>
        public long CurrentTime { get => MathUtilities.TicksToUnixTimestamp(DateTime.UtcNow.Ticks + _timeDelta);  }

        public int LocalZoneOffset
        {
            get
            {
                return TimeZoneInfo.Local.BaseUtcOffset.Hours;
            }
        }

        public long NextMidnight => PrevMidnight + SecondsInDay;
        public long PrevMidnight => CurrentTime - CurrentTime % SecondsInDay;

        /// <summary>
        /// Время, когда у игрока будет полночь. Переменную вернет тайстампе
        /// </summary>
        public long LocalNextMidnight => LocalPrevMidnight + SecondsInDay;
        public long LocalPrevMidnight => LocalTime - LocalTime % SecondsInDay;

        /// <summary>
        /// Локальное время игрока. Не реагирует на перевод времени играком.
        /// Работает как серверное время + временная зона игрока - офсет временной зоны сервера
        /// </summary>
        public long LocalTime => ServerTimeToLocalTime(CurrentTime);

        /// <summary>
        /// Локальная дата игрока. Не реагирует на перевод времени играком.
        /// Работает как серверное время + временная зона игрока
        /// </summary>
        public DateTime LocalDateTime => MathUtilities.UnixTimestampToDateTime(LocalTime);

        /// <summary>
        /// Cерверное время в формате DateTime
        /// </summary>
        public DateTime CurrentDateTime => MathUtilities.UnixTimestampToDateTime(CurrentTime);

        public readonly int SecondsInDay = 86400;

        public TimeManager(IMainConfig mainConfig)
        {
            _mainConfig = mainConfig;
            _zeroTime = DateTime.UtcNow.Ticks;
            _timeDelta = 0;
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged += OnPlaymode;
#endif
        }

        private async void StartClock()
        {
            while (_tiking)
            {
                try
                {
                    if (DateTime.UtcNow.Ticks - _checkTime > CHECK_BORDER)
                    {

                    }
                    MessageBroker.Default.Publish(new EverySecondSignal());
                    if (CurrentTime == PrevMidnight) // в полночь, в ходе математических преобразований, текущее время становится временем предыдущей полночи
                    {
                        MessageBroker.Default.Publish(new OnMidnightSignal());
                    }
                    if (LocalTime == LocalPrevMidnight)
                    {
                        MessageBroker.Default.Publish(new OnLocalMidnightSignal());
                    }
                    /// Каждую минуту файрим сигнал, что в игре прошла минута
                    /// Важно!
                    /// При первом запуске игры минута будет отсчитана от серверного времени, то есть не обязательно первая минута отсчитается спустя ровно 60 секунд,
                    /// а именно при истечению (60 - остаток деления по модулю 60) секунд от стартового серверного времени.
                    /// Все последующие минуты идут по 60 секунд
                    if (RemainderToNextMinute() == 0)
                    {
                        MessageBroker.Default.Publish(new OnMinutePassedSignal());
                        MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.MinutePassed));
                    }
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                
                await UniTask.Delay(1000);
            }
        }

#if UNITY_EDITOR
        private void OnPlaymode(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode)
                Dispose();
        }
#endif

        /// <summary>
        /// Сколько осталось секунд до достижения целой внутриигровой минуты
        /// </summary>
        /// <returns></returns>
        public long RemainderToNextMinute()
        {
            return CurrentTime % 60;
        }

        /// <summary>
        /// Обновляем серверное время. Время приходит через с сигнал в HttpService 
        /// на каждый ответ от сервера. Время берется из заголовка ответа.
        /// </summary>
        protected void OnUpdateServerTime(UpdateServerTimeSignal signal)
        {
            int newTime = signal.Time;
            if (_mainConfig.DebugOptions.ExtendedLogHTTP)
            {
                Debug.Log("Sync server time = " + newTime.ToString());
            }
#if UNITY_EDITOR
                if (_mainConfig.DebugOptions.OverrideServerTime)
            {
                newTime = (int)_mainConfig.DebugOptions.OverridedServerTime;
            }
#endif
            if (newTime != CurrentTime)
            {
                _zeroTime = DateTime.UtcNow.Ticks;
                _checkTime = DateTime.UtcNow.Ticks;
                _timeDelta = MathUtilities.UnixTimestampToDateTime(newTime).Ticks - _zeroTime;
                MessageBroker.Default.Publish(new OnServerTimeUpdatedSignal());
            }
        }

        /// <summary>
        /// В игре прошла одна минута

        /// </summary>
        /// <param name="signal"></param>


        public long ServerTimeToLocalTime(long time)
        {
            return time + LocalZoneOffset * 3600;
        }

        /// <summary>
        /// Cоздать таймер обратного отсчета. Например для отсчета изготовления крафта
        /// </summary>
        /// <param name="startTime">Время старта таймера. (прим. время запуска крафта)</param>
        /// <param name="duration">Длительность таймера. (прим. время изготовления крафта)</param>
        /// <param name="tickCallback">Коллбек срабатывает каждую секунду и говорит сколько секунд еще осталось</param>
        /// <param name="progressCallback">Коллбек срабатывает каждую секунду и говорит какой прогресс таймера. От 0 до 1</param>
        /// <param name="finishCallback">Коллбек срабатывает когда таймер закончил свою работу. Досчитал до 0</param>
        /// <returns></returns>
        public CountdownTimer CreateCountdownTimer(int duration, Action finishCallback = null)
        {
            return new CountdownTimer(this, this.CurrentTime, duration, finishCallback);
        }
        public CountdownTimer CreateCountdownTimer(int startTime, int duration, Action finishCallback = null)
        {
            return new CountdownTimer(this, startTime, duration, finishCallback);
        }
        public CountdownTimer CreateCountdownTimer(DateTime endDate, Action finishCallback)
        {
            DateTimeOffset dateTimeOffset = endDate;
            return new CountdownTimer(this, this.CurrentTime, Convert.ToInt32(dateTimeOffset.ToUnixTimeSeconds() - this.CurrentTime), finishCallback);
        }

        public void Dispose()
        {
            _tiking = false;
        }

        ~TimeManager()
        {
            Dispose();
        }

        public void Initialize()
        {
            StartClock();
        }
    }
}