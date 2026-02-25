
#region Core
using Zenject;
using UApp.Core.DataModels;
using UApp.Core.InputOutput;
using UApp.Core.Locits;
using UApp.Core.Main.Interfaces;
using UApp.Core.MainModule.Invoker;
using UApp.Core.DataModels.Private;
using UApp.Core.UI.Windows;
using UApp.Core.Main;
using UApp.Core.Services.Assets;
using UApp.Core.Managers.Command;
#endregion

#region Client
using UApp.Client.Managers;
using UApp.Client.Configs;
using UApp.Client.Controllers.Triggers;
using UApp.Client.DataModels.Providers;
using UApp.Client.Providers;
using UApp.Client.Media;
using UApp.Client.Services;
using UApp.Client.UI.Workers;
using UApp.Client.UI.Window.Behaviours;
using UApp.Client.UI.Windows;
using UApp.Client.DataModels.Private;
using UApp.Client.DataModels.Public;
using UApp.Client.Models.Public;
using UApp.Client.Models.Private;

#endregion

namespace UApp.Client.Installers
{
    //Example
    public class EngineInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            //Container.BindInterfacesTo<BaseConfig>().AsSingle().NonLazy(); //Вынесено в инсталлер игры
            //Container.BindInterfacesAndSelfTo<TechnicalMessageManager>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<BootInvoker>().AsSingle().NonLazy();
            Container.BindExecutionOrder<BootInvoker>(-100);
            Container.Bind<IAssetService>().To<AddressableAssetService>().AsSingle();
            Container.BindInterfacesTo<AddressableLoadingManagerMock>().AsSingle();
            Container.BindInterfacesTo<CamerasManager>().AsSingle();
            //Container.BindInterfacesTo<CommandManager>().AsSingle().NonLazy();

#if UNITY_ANDROID
            //Container.BindInterfacesAndSelfTo<Adapters.Social.Android.FacebookAdapter>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<GoogleLoginAdapter>().AsSingle().NonLazy();
#elif UNITY_IOS
        //Container.BindInterfacesAndSelfTo<Adapters.Social.iOS.FacebookAdapter>().AsSingle().NonLazy();
        //Container.BindInterfacesAndSelfTo<AppleAuthAdapter>().AsSingle().NonLazy();
#endif
            //Container.BindInterfacesTo<ComplexAnalysisManager>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<AdsManager>().AsSingle().NonLazy();
            Container.BindInterfacesTo<WrappedUnityLogger>().AsSingle();

            Container.BindInterfacesTo<ClientTimeManager>().AsSingle().NonLazy();
            Container.BindInterfacesTo<LockitsManager>().AsSingle().NonLazy();
            Container.BindInterfacesTo<GameConfig>().AsSingle().NonLazy();
            Container.BindInterfacesTo<DebugOptionsProxy>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SceneLoader>().AsSingle();
            Container.BindInterfacesTo<AuthenticationManager>().AsSingle();

            //Container.BindInterfacesTo<TriggersManager>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<LevelingManager>().AsSingle().NonLazy();
           
            Container.BindInterfacesTo<PublicModelProvider>().AsSingle().NonLazy();
            Container.BindInterfacesTo<SpriteAssetProvider>().AsSingle();
            Container.BindInterfacesTo<RuntimeModelProvider>().AsSingle().NonLazy();
            Container.BindInterfacesTo<SoundAdapter>().AsSingle().NonLazy();

            //Container.BindInterfacesTo<StockManager>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<StockCapacityService>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<ItemsViewTransactionManager>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<SpentWorker>().AsSingle();
            //Container.BindInterfacesTo<FlyRewardWorker>().AsSingle();
            //Container.BindInterfacesTo<MaterialRewardWorker>().AsSingle();
            
            //Container.BindInterfacesTo<RewardTemplateProvider>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<ItemProvider>().AsSingle().NonLazy();



            Container.Bind<WindowBehavioursRegister>().AsSingle();

            //Container.BindInterfacesAndSelfTo<FirebaseConnector>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<FirebaseCrashlyticsAdapter>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<FirebaseAnalyticsAdapter>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<DevToDevAdapter>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<AppsFlyerAdapter>().AsSingle().NonLazy();
#if UNITY_EDITOR
            Container.BindInterfacesTo<EditorWindowManager>().AsSingle().NonLazy();
#else
            Container.BindInterfacesTo<WindowManager>().AsSingle().NonLazy();
#endif

            //Container.BindInterfacesTo<SyncManagerLocal>().AsSingle().NonLazy();
            //Container.BindInterfacesTo<LocalTransactionValidationService>().AsSingle();

            BindDataModels();
        }

        private void BindDataModels()
        {
            //Container.BindInterfacesAndSelfTo<SavingScheduler>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<InputModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<StockModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<TriggersModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<TriggersPublicModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<ComplexAnalysisPrivateModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<ComplexAnalysisPublicModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<PlayerModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<CurrencyPublicModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<PurchasesViewPublicModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<PurchaseOffersPublicModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<RewardTemplatePublicModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<PurchasePrivateModel>().AsSingle().NonLazy();
            //Container.BindInterfacesAndSelfTo<ShopPublicModel>().AsSingle().NonLazy();

            //Container.BindInterfacesAndSelfTo<PublicModel>().AsSingle().NonLazy();
        }
    }
}