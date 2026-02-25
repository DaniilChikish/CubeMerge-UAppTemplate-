using UApp.Client.UI.Workers;
using System;

namespace UApp.Client.UI.Components
{
    /// <summary>
    /// Класс, который хранит в себе параметры того, как нужно начислить награду игроку
    /// </summary>
    public class ChestRewardParams : RewardViewParams
    {
        /// <summary>
        /// Режими заднего фона для окна сундука (блюр, фэйдер, тд)
        /// </summary>
        public enum BackgroundWindow
        {
            DefaultBlur,
            Fader
        }

        /// <summary>
        /// Локаль текстадля заголовка (опционально)
        /// </summary>
        public string TitleText;

        /// <summary>
        /// Можно показывать рекламу? 
        /// </summary>
        public bool IsShowAds;

        /// <summary>
        /// Имя скина сундука
        /// </summary>
        public string SkinName;

        /// <summary>
        /// Тип окна для заднего фона
        /// </summary>
        public BackgroundWindow BackgroundWindowType;

        public Action OnClick;

        public Type WindowBehaviourType;

        public ChestRewardParams() : base(RewardViewType.Chest.ToString()) { }
        public ChestRewardParams(RewardViewParams clone) : base(clone, RewardViewType.Chest.ToString()) { }

        public RewardViewParams SetOnClick(Action onClick)
        {
            OnClick = onClick;
            return this;
        }
    }
}