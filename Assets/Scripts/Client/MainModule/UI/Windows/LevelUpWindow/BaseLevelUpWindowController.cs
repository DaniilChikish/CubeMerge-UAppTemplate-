using Cysharp.Threading.Tasks;
using UApp.Core.UI.Windows.Controllers;

namespace UApp.Client.UI.Windows
{
    internal abstract class BaseLevelUpWindowController : BaseWindowController<BaseLevelUpWindowController.Params>
    {
        public const string PrefabName = "LevelUpWindow";

        public override void Initialize()
        {

        }

        protected override async UniTask BeforeOpenHookAsync()
        {
            await base.BeforeOpenHookAsync();

            UpdateLevelTxt();

            InitReward();
            CreateReward();

            InitContent();
        }

        /// <summary>
        /// Обновить текст уровня игрока
        /// </summary>
        protected abstract void UpdateLevelTxt();

        /// <summary>
        /// Подготовить награду, который нужно показать игроку
        /// </summary>
        protected abstract void InitReward();

        /// <summary>
        /// Создать награду, которую игрок получит за получение текущего уровня
        /// </summary>
        protected abstract void CreateReward();

        /// <summary>
        /// Подготовить контент, который нужно показать игроку
        /// </summary>
        protected abstract void InitContent();

        protected override void BeforeCloseHook()
        {
            base.BeforeCloseHook();
            GiveRewardToPlayer();
            ConfirmLevelUp();
        }
        /// <summary>
        /// Отметить получение уровня
        /// </summary>
        public abstract void ConfirmLevelUp();
        /// <summary>
        /// При закрытии окна, дать игроку награду
        /// </summary>
        public abstract void GiveRewardToPlayer();

        public class Params : BaseWindowParams
        {
            public int Level;
        }
    }
}
