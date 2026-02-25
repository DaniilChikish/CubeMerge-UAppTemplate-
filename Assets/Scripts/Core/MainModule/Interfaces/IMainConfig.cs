using System.Collections.Generic;

namespace UApp.Core.Main.Interfaces
{
    public interface IMainConfig
    {
        string PrivateDataPath { get; }
        string PublicDataPersistentPath { get; }
        string PublicDataStreamingPath { get; }
        /// <summary>
        /// Поддерживаемые языки
        /// </summary>
        List<string> Langs { get; }
        /// <summary>
        /// Мова девайса
        /// Якщо ми її не підтримуємо тоді 'en'
        /// </summary>
        string DefaultLang { get; }
        string GetMainSceneId();
        int TargetFrameRate { get; }

        /// <summary>
        /// Временной промежуток в котором игнорируеется повторное воспроизведение звука. Нужно для борьбы со спамом 
        /// одинаковых звуков, когда громкость из-за этого повышается.
        /// </summary>
        float SameSoundTimeout { get; }

        /// <summary>
        /// Cсылка на страничку игры в апп сторе или плей маркете
        /// </summary>
        string MarketUrl { get; }
        
        /// <summary>
        /// Ид игры в апп сторе или плей маркете
        /// </summary>
        string StoreId { get; }

        /// <summary>
        /// Ссылка на страницу игры в Фейсбук.
        /// </summary>
        string FacebookGroupUrl { get; }

        /// <summary>
        /// Адрес почты поддержки игроков.
        /// </summary>
        string SupportMail { get; }

        IDebugOptions DebugOptions { get; }
        bool IsCollectCrashlytics { get; }
        bool IsRegularLogSendToCrashlytics { get; }
        bool IsWarningsSendToCrashlytics { get; }
    }
}
