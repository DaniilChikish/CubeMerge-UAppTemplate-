using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UApp.Client.DataModels.Private;
using UApp.Client.Signals;
using UApp.Client.UI.Windows;
using UApp.Client.Utility;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UApp.Core.Managers.Command;
using UApp.Core.UI.Interfaces;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Behaviors;
using UniRx;
using UnityEngine;

namespace UApp.Client.Managers
{
    public class LevelingManager : BaseAsyncBootable
    {
        private const float _weightDisplace = 1f;
        protected readonly IWindowManager windowManager;
        protected readonly IGameManager gameManager;

        protected PlayerModel PlayerModel;
        protected IStockManager stockManager;
        protected bool waitWhileWillClosedWindow;

        private readonly ICommandManager _commandManager;
        protected readonly IRuntimeModelProvider _privateModelProvider;

        private bool _openWindowAllowed = true;

        protected override List<Type> Dependencies => new List<Type>(base.Dependencies) { typeof(IRuntimeModelProvider), typeof(IStockManager) };
        protected LevelingManager(
            IRuntimeModelProvider privateModelProvider,
            IWindowManager windowManager,
            IGameManager gameManager,
            IStockManager stockManager,
            ICommandManager commandManager) : base()
        {
            this.windowManager = windowManager;
            this.gameManager = gameManager;
            _privateModelProvider = privateModelProvider;
            this.stockManager = stockManager;
            _commandManager = commandManager;
        }

        public override async UniTask InitializeAsync()
        {
            MessageBroker.Default.Receive<GameStartedSignal>().Subscribe(OnGameStartedSignal).AddTo(disposables);
            PlayerModel = _privateModelProvider.Get<PlayerModel>();
        }

        /// <summary>
        /// Сигнал о том, что все классы были проинициализированы
        /// </summary>
        private void OnGameStartedSignal(GameStartedSignal signal)
        {
            InitializeManager();
        }

        /// <summary>
        /// Проинициализоровать все данные для работы LevelManager
        /// </summary>
        protected virtual void InitializeManager()
        {
            MessageBroker.Default.Receive<StockChangedSignal>().Subscribe(OnStockChanged).AddTo(disposables);    // слушаем обновление склада
            MessageBroker.Default.Receive<GameEventSignal>().Subscribe(OnGameEvent).AddTo(disposables);
        }

        private void OnGameEvent(GameEventSignal obj)
        {
            if (obj.Eventname == BaseGameEvents.TutorialCompleted ||
                obj.Eventname == BaseGameEvents.LoadingScreenClosed)
                CheckLevelUp();
        }

        /// <summary>
        /// Данные склада были обновлены.
        /// </summary>
        private void OnStockChanged(StockChangedSignal signal)
        {
            if (signal.Id == CurrencyName.Experience)
            {
                CheckLevelUp();
            }
        }

        /// <summary>
        /// Проверяем, нужно повысить уровень игрока?
        /// </summary>
        public void CheckLevelUp(bool bypassLock = false)
        {
            if (waitWhileWillClosedWindow || !IsNeedLevelUp()) //основное условие
            {
                // склад обновился, но окно LevelUp уже в очереди на показ. 
                // или если у игрока недостаточно опыта
                return;
            }

            if (!_openWindowAllowed && !bypassLock) //блокиратор
            {
                //туториал или окно заблокировано
                //и не задействован обход блокиратор(при принудительной проверке)
                return;
            }

            waitWhileWillClosedWindow = true;
            if (windowManager.HasOpenWindow() || windowManager.HasWindowInQueue() || _commandManager.Working)
                DelayedWindowOpen(bypassLock);
            else
                OpenWindowLevelUp();
        }

        /// <summary>
        /// Окно откроется как только закроются другие которые могут мешать.
        /// </summary>
        private async void DelayedWindowOpen(bool bypassLock)
        {
            await UniTask.WaitWhile(() => windowManager.HasOpenWindow() || windowManager.HasWindowInQueue() || _commandManager.Working);

            if (!_openWindowAllowed && !bypassLock)
            {
                waitWhileWillClosedWindow = false;
                return;
            }
            OpenWindowLevelUp();
        }

        /// <summary>
        /// Показать окно с получением нового уровня
        /// </summary>
        protected void OpenWindowLevelUp()
        {
            var parameters = new BaseLevelUpWindowController.Params
            {
                //вызываем окно для следующего уровня игрока
                Level = PlayerModel.Progress.Level + 1
                //инкремент значения уровня игрока произойдет по закрытию окна
            };

            // Перед открытием окна LevelUpWindow, проверяем, есть ли в очереди открытые окна?
            // Если есть, то проверяем, можем ли мы закрыть все окна в очереди и открыть окно LevelUpWindow
            // Если окно в очереди нельзя закрыть, то просто добавить окно LevelUpWindow в очередь
            if (windowManager.HasOpenWindow() && _weightDisplace > windowManager.GetTopWindow().WeightDisplace)
            {
                parameters.WindowBehaviourType = typeof(HideOtherWindowBehaviour);
            }

            MessageBroker.Default.Publish(new OpenWindowSignal(BaseLevelUpWindowController.PrefabName)
            {
                CustomParams = parameters
            });
        }

        /// <summary>
        /// Слушаем закрытие окна с повышением уровня
        /// </summary>
        public void ConfirmLevelUp()
        {
            waitWhileWillClosedWindow = false;

            // 2. Снять у игрока со склада xp 
            TakeExperience();
            GiveRewardForLevel();
            // 3. Начислить игроку новый уровень
            PlayerModel.Progress.Level++;

            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.LevelUp).Add(EventParams.Level, PlayerModel.Progress.Level));
        }

        /// <summary>
        /// Проверяем, нужно ли повысить игроку уроыень
        /// </summary>
        public bool IsNeedLevelUp()
        {
            return stockManager.Currency.HasItem(CurrencyName.Experience, NextLevelExp());
        }

        public int NextLevelExp()
        {
            var K = 10;
            return Mathf.RoundToInt(K * Mathf.Pow(PlayerModel.Progress.Level, 2));
        }

        public List<KeyValuePair<string, int>> GetRewardForLevel()
        {
            return new List<KeyValuePair<string, int>>
            {
                new KeyValuePair<string, int>( CurrencyName.Soft, Mathf.RoundToInt(20 * Mathf.Sqrt(PlayerModel.Progress.Level)) * 5),
                new KeyValuePair<string, int>(CurrencyName.Hard,10)
            };
        }

        /// <summary>
        /// Снять у игрока XP за уровень
        /// </summary>
        protected bool TakeExperience()
        {
            return stockManager.TakeCurrency(CurrencyName.Experience, NextLevelExp(), "LevelManager", true);
        }
        protected void GiveRewardForLevel()
        {
            stockManager.AddCurrencyAsReward(GetRewardForLevel(), "LevelManager", true);
        }
    }
}