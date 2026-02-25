//using DevToDev.Analytics;
//using UApp.Client.Adapters.Analytic.AppsFlyer;
//using UApp.Client.Adapters.Analytic.DevToDev;
//using UApp.Client.Adapters.Analytic.Interfaces;
//using UApp.Client.Controllers.ADS;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using System.Globalization;

namespace UApp.Client.Configs
{
    /// <summary>
    /// Класс для хранения различных свойств и параметров приложения
    /// </summary>
    public class GameConfig : IDisposable, IMainConfig/*, IADSConfig, IDevToDevConfig, IAppsFlyerConfig*/
    {
        private string PersistentDataPath { get; set; }
        private string StreamingAssetsPath { get; set; }

        public string PrivateDataPath => PersistentDataPath + "/UserData";
        public string PublicDataPersistentPath => PersistentDataPath + "/GameData";
        public string PublicDataStreamingPath => StreamingAssetsPath + "/GameData";
//        public StatisticSendingMode StatisticSendingMode =>
//#if PRE_PRODUCTION
//            StatisticSendingMode.Testing;
//#elif PRODUCTION
//            StatisticSendingMode.Production;
//#else
//            StatisticSendingMode.None;
//#endif
//        string IDevToDevConfig.DevToDevPlatformAppKey =>
//#if UNITY_ANDROID
//            "6c200878-df01-0e7a-b8a7-51bd4dbc6637";
//#elif UNITY_IOS
//            "-";
//#elif UNITY_STANDALONE_WIN
//            "-";
//#endif
//        /// <summary>
//        /// DevToDev config 
//        /// </summary>
//        DTDAnalyticsConfiguration IDevToDevConfig.DTDAnaliticsConfig => new DTDAnalyticsConfiguration
//        {
//            ApplicationVersion = Application.version,
//#if PRE_PRODUCTION
//                    LogLevel = DTDLogLevel.Error,
//#elif PRODUCTION
//                    LogLevel = DTDLogLevel.No,
//#else
//            LogLevel = DTDLogLevel.Debug,
//#endif
//            TrackingAvailability = DTDTrackingStatus.Enable
//        };
//        string IAppsFlyerConfig.AppsFlyerDevKey =>
//#if UNITY_ANDROID
//            "qJCigsF3bBJgX3m8qKMjm7";
//#elif UNITY_IOS
//            "-";
//#elif UNITY_STANDALONE_WIN
//                "qJCigsF3bBJgX3m8qKMjm7";
//#endif
//        string IAppsFlyerConfig.AppsFlyerAppId =>
//#if UNITY_ANDROID
//            null;
//#elif UNITY_IOS
//            "-";
//#elif UNITY_STANDALONE_WIN
//                null;
//#endif

        /// <summary>
        /// Поддерживаемые языки
        /// </summary>
        public List<string> Langs { get; } = new List<string>
        {
            "en",
            //"fr",
            //"de",
            //"pl",
            //"uk"
            //"es",
            //"it",
            //"pt",
        };

        public string DefaultLang
        {
            get
            {
                var systemLangCode = CultureInfo.InstalledUICulture.TwoLetterISOLanguageName;
                return Langs.Contains(systemLangCode) ? systemLangCode : "en";
            }
        }

        public string PrivacyPolicyURL => "";

        public string TermsOfUseURL => "";

        public string DoNotSellInfoDataURL => "";

        public string GetMainSceneId() => "Main";

        public int TargetFrameRate => 60;
        public float SameSoundTimeout => 0.1f;

#if UNITY_IOS
        public string StoreId => "1598307047";
#else
        public string StoreId => Application.identifier;
#endif

        public string FacebookGroupUrl => "";
        public string SupportMail => "";

        public string SocialFacebookUrl => "";

#if UNITY_IOS
        public string MarketUrl => $"itms-apps://itunes.apple.com/app/id{StoreId}";
#elif STORE_AMAZON
        public string MarketUrl => $"amzn://apps/android?p={StoreId}";
#else
        public string MarketUrl => $"market://details?id={StoreId}";
#endif
        public int PlayerNameMaxLength => 20;

        public string DefaultAvatar => "default";
        public string DefaultPlayerName => "default";

        public IDebugOptions DebugOptions => DebugOptionsProxy.Instance;

        public bool IsCollectCrashlytics => true;

        public bool IsRegularLogSendToCrashlytics => false;

        public bool IsWarningsSendToCrashlytics => false;

        public bool IsAdsAdapterExtendedLog => false;

        public string AdsAppKey => "";

        public GameConfig()
        {
            PersistentDataPath = Application.persistentDataPath; //%userprofile%\AppData\LocalLow\<companyname>\<productname>
            StreamingAssetsPath = Application.streamingAssetsPath;
        }

        public void Dispose()
        {
            //ignored
        }
    }
}