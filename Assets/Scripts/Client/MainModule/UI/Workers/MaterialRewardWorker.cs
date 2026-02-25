using System.Linq;
using UApp.Client.DataModels.Private;
using UApp.Client.Managers;
using UApp.Client.Providers;
using UApp.Client.Signals;
using UApp.Client.UI.Components;
using UApp.Client.UI.Windows.RewardMaterialWindow;
using UApp.Core.UI.Signals;
using UApp.Core.UI.Windows.Behaviors;
using UniRx;
using Zenject;

namespace UApp.Client.UI.Workers
{
    /// <summary>
    /// 
    /// </summary>
    public class MaterialRewardWorker : BaseRewardWorker
    {
        public override int Priority => 2;
        public MaterialRewardWorker(
            DiContainer diContainer,
            ItemsViewTransactionManager resourceManager,
            ICurrencyProvider itemProvider,
            IStockModel stockModel)
            : base(diContainer, resourceManager, itemProvider, stockModel)
        {

        }

        public override bool CanExecute(RewardSignal signalData)
        {
            if (signalData.Params.ViewType == RewardViewType.Material.ToString() ||
                signalData.Params.ViewType == RewardViewType.BestMaterial.ToString() ||
                signalData.Params.ViewType == RewardViewType.Chest.ToString() ||
                signalData.Params.ViewType == RewardViewType.TitleMaterial.ToString())
            {
                return true;
            }

            return false;
        }

        public override void Execute(RewardSignal signal)
        {
            var contents = IdentifyEntity(signal.Reward);

            if (signal.Params.ViewType == RewardViewType.BestMaterial.ToString())
            {
                BestMaterialRewardParams handleParams;
                if (signal.Params is BestMaterialRewardParams materialParams)
                    handleParams = materialParams;
                else
                    handleParams = new BestMaterialRewardParams(signal.Params);
                // 2.2 Окно с отображением наград, но есть самая крутая награда, которая отображается по центру экрана
                // А все второстепенные награды отображаются внизу окна
                MessageBroker.Default.Publish(new OpenWindowSignal(BestRewardMaterialWindowController.PrefabName)
                {
                    CustomParams = new BestRewardMaterialWindowController.Params
                    {
                        Contents = contents.ToList(),
                        WindowBehaviourType = typeof(PopUpWindowBehaviour),
                        ViewParams = handleParams,
                        OnClose = handleParams.OnComplete,
                        MechanickTag = signal.MechanickTag
                    }
                });
            }
            else
            if (signal.Params.ViewType == RewardViewType.TitleMaterial.ToString())
            {
                MaterialTitleRewardParams handleParams;
                if (signal.Params is MaterialTitleRewardParams materialParams)
                    handleParams = materialParams;
                else
                    handleParams = new MaterialTitleRewardParams(signal.Params);
                // 2.3 Показать окно с материальчиками и тайтлом
                MessageBroker.Default.Publish(new OpenWindowSignal(RewardMaterialTitleWindowController.PrefabName)
                {
                    CustomParams = new RewardMaterialTitleWindowController.Params
                    {
                        Contents = contents,
                        WindowBehaviourType = typeof(PopUpWindowBehaviour),
                        ViewParams = handleParams,
                        OnClose = handleParams.OnComplete,
                        MechanickTag = signal.MechanickTag
                    }
                });
            }
            else
            {
                MaterialRewardParams handleParams;
                if (signal.Params is MaterialRewardParams materialParams)
                    handleParams = materialParams;
                else
                    handleParams = new MaterialRewardParams(signal.Params);
                // 2.1 Показать окно с материальчиком
                var windowName = RewardMaterialWindowController.PrefabName;
                if (!string.IsNullOrEmpty(handleParams.OverrideWindowName))
                    windowName = handleParams.OverrideWindowName;

                MessageBroker.Default.Publish(new OpenWindowSignal(windowName)
                {
                    CustomParams = new RewardMaterialWindowController.Params
                    {
                        Contents = contents.ToList(),
                        WindowBehaviourType = typeof(PopUpWindowBehaviour),
                        ViewParams = handleParams,
                        OnClose = handleParams.OnComplete,
                        MechanickTag = signal.MechanickTag
                    }
                });
            }
        }
    }
}