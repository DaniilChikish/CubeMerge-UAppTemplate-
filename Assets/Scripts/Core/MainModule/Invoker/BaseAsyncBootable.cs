
using UApp.Core.Main.Signals;
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using Zenject;
using Utility.Extensions;
using UniRx;

namespace UApp.Core.Main
{
    /// <summary>
    /// Implementation for common functions of IAsyncBootable managers.
    /// Реализация методов общих для IAsyncBootable менеджеров.
    /// </summary>
    public abstract class BaseAsyncBootable : IAsyncBootable, IDisposable
    {
        [Inject] protected readonly IWrappedLogger logger;
        private readonly string _logerTag;
        protected bool isInitialised = false;
        protected List<IDisposable> disposables = new List<IDisposable>();

        protected BaseAsyncBootable()
        {
            _logerTag =$"[{this.GetType().Name}]";
        }
        
        protected virtual List<Type> Dependencies { get => new List<Type> { }; }

        /// <summary>
        /// Скільки займає ініціалізація
        /// Тільки для візуала
        /// </summary>
        public virtual float LoadingWeight => 1;
        /// <summary>
        /// Процес ініціалізації
        /// Тільки для візуала
        /// </summary>
        /// <returns></returns>
        public virtual float GetLoadingProgress() => 0;
        public virtual void Initialize()
        {
            MessageBroker.Default.Publish(new BootRegistrationSignal
            {
                TypeRef = this,
                Dependencies = this.Dependencies,
            });
        }

        public abstract UniTask InitializeAsync();

        public void MakeInitialised()
        {
            isInitialised = true;
        }

        public bool IsInitialized() => isInitialised;

        protected void Log(string message, string color = "white", LogLevel level = LogLevel.Info)
        {
            logger.Log(this._logerTag, message, level, color);
        }
        protected void LogWarning(string message)
        {
            logger.Log(this._logerTag, message, LogLevel.Warning, "gray");
        }
        protected void LogError(string message)
        {
            logger.Log(this._logerTag, message, LogLevel.Error, "orange");
        }
        public virtual void Dispose()
        {
            foreach (var entry in disposables)
            {
                entry.Dispose();
            }
            disposables.Clear();
        }
        ~BaseAsyncBootable()
        {
            Dispose();
        }
    }
}
