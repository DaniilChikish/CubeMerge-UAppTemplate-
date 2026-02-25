namespace UApp.Core.Main.Signals
{
    /// <summary>
    /// Базовый класс событий для сигнала <see cref="GameEventSignal"/>. Используется для расширения в коде игры.
    /// </summary>
    public class BaseGameEvents
    {
        /// <summary>
        /// Уровень получен
        /// params: amount - player level;
        /// </summary>
        public static string LevelUp => "level_up";

        /// <summary>
        /// Диалог завершен
        /// params: if - dialog Id;
        /// </summary>
        public static string DialogClosed => "dialog_closed";

        /// <summary>
        /// Предмет куплен за хард
        /// value: count;
        /// params: id - item id.
        /// </summary>
        public static string ItemBuy => "item_buy";

        /// <summary>
        /// Набор предметов куплен за хард
        /// value: count;
        /// params: id - item id.
        /// </summary>
        public static string ItemsBundleBuy => "item_bundle_buy";

        /// <summary>
        /// Предмет зачислен на склад
        /// value: count;
        /// params: id - item id.
        /// </summary>
        public static string ItemGet => "item_get";

        /// <summary>
        /// Добавлен новый юнит
        /// value: count;
        /// params: id - item id.
        /// </summary>
        public static string UnitAdd => "unit_add";

        /// <summary>
        /// Юнит удалён
        /// value: count;
        /// params: id - item id.
        /// </summary>
        public static string UnitRemove => "unit_remove";

        /// <summary>
        /// Предмет продан за софт
        /// value: count;
        /// params: id - item id.
        /// </summary>
        public static string ItemSell => "item_sell";

        /// <summary>
        /// Предмет списан со склада
        /// value: count;
        /// params: id - item id.
        /// </summary>
        public static string ItemSpent => "item_spent";

        /// <summary>
        /// Этап ачивки выполнен
        /// value: ach Id;
        /// </summary>
        public static string AchievementCompleted => "ach_completed";

        /// <summary>
        /// туторриал начат
        /// value: tutorial Id;
        /// </summary>
        public static string TutorialOpened => "tutorial_opened";
        /// <summary>
        /// туторриал окончен
        /// value: tutorial step index;
        /// </summary>
        public static string TutorialStep => "tutorial_step";
        /// <summary>
        /// туторриал окончен
        /// value: tutorial Id;
        /// </summary>
        public static string TutorialCompleted => "tutorial_completed";

        /// <summary>
        /// Загрузочный экран закрылся
        /// Без параметров
        /// </summary>
        public static string LoadingScreenClosed => "loading_screen_closed";
        
        /// <summary>
        /// Bсе AsyncBootable были проинициализированы!
        /// Без параметров
        /// </summary>
        public static string GameStarted => "game_started";

        /// <summary>
        /// Совершена покупка в магазине
        /// </summary>
        public static string Purchase => "purchase";

        /// <summary>
        /// Просмотр рекламы завершен успешно
        /// </summary>
        public static string AdsComplete => "ads_complete";

        /// <summary>
        /// Игрок принял политику приватности
        /// </summary>
        public static string PrivacyAccepted => "privacy_accepted";
                
        /// <summary>
        /// В игре прошла одна минута
        /// </summary>
        public static string MinutePassed => "minute_passed";

        /// <summary>
        /// 
        /// </summary>
        public static string CSA_Triggered => "complex_situation_analyser_triggered";

        /// <summary>
        /// Алерт для логна для фэйсбука
        /// </summary>
        public static string IsFacebookLogged => "isFacebookLogged";
    }
}