using Cysharp.Threading.Tasks;
using UApp.Core.DataModels.Private.Schemes;
using UApp.Core.DataModels.Signals;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Core.DataModels.Private
{
    /// <summary>
    /// Базовый класс приватной модели. Приватная модель хранит в себе приватные данные, то есть те данные, которые генерирует игрок.
    /// Модель умеет сохранять/считывать данные на/с устройства пользователя. 
    /// Приватными моделями управляет <see cref="RuntimeModelProvider"/>
    /// </summary>
    /// <typeparam name="T">Модель работает в связке с схемой <see cref="IPrivateModelScheme"/></typeparam>
    public abstract class BaseRuntimeModel<T> : IRuntimeModel where T : IPrivateModelScheme, new()
    {
        /// <summary>
        /// Нужно ли изменить поведение так, чтобы НЕ отправлять на сервер изменения в модели
        /// Необходимо для тех случаев, когда данные нужно хранить исключительно локально
        /// По умолчанию стоит false
        /// </summary>
        protected bool DontSendChanges { get; private set; }
        protected bool IsReadonly { get; private set; }
        [Inject] protected IMainConfig MainConfig;
        [Inject] protected SavingScheduler _savingScheduler;
        [Inject] private IWrappedLogger _logger;

        //private CancellationTokenSource _delaySaveCancellationToken;

        /// <summary>
        /// Под этим именем сохраняем документ в базу данных
        /// </summary>
        public abstract string DataName { get; }
        /// <summary>
        /// Под этим именем сохраняем документ на диск
        /// (для болшинства моделей равно DataName)
        /// </summary>
        public virtual string FileName => DataName;

        /// <summary>
        /// Сохраняемые данные
        /// </summary>
        protected T Data;

        /// <summary>
        /// Флаг блокировки сохранения на девайс, чтобы два потока одновременно не сохраняли
        /// </summary>
        public bool SaveLock { get; set; }
        public int Tick { get; set; }
        /// <summary>
        /// Флаг, который ставит рекест на сохранение в очередь 
        /// </summary>
        private bool _saveRequestPending = false;
        /// <summary>
        /// Счетчик фреймов, если достигает нужного значения, то данные сохраняются 
        /// </summary>
        private int _frames = 0;
        private bool _initialized;

        public BaseRuntimeModel()
        {
            IsReadonly = false;
            SaveLock = false;
            Tick = 0;
        }
        public BaseRuntimeModel(bool isReadonly, bool dontSendChanges = false)
        {
            IsReadonly = isReadonly;
            DontSendChanges = dontSendChanges;
        }

        /// <summary>
        /// Абстрактная функция 
        /// </summary>
        public virtual void Setup()
        {
            Data = new T();
            //SaveAsync(false).WrapErrors();
            _initialized = true;
        }

        public virtual void Initialize()
        {
            Data ??= new T();
            _initialized = true;
        }

        public bool IsInitialized()
        {
            return _initialized;
        }

        /// <summary>
        /// Обновляем данные пришедшие с сервера
        /// </summary>
        /// <param name="inData"></param>
        public virtual async UniTask Merge(Dictionary<string, object> inData)
        {
            if (Data == null)
            {
                _logger.LogError(DataName, $"Merge not inited document! {GetType()}");
            }

            //предполагаем что нам приходят только измененные поля и заменяем их у нас
            Data.Deserialize(inData);
        }

        /// <summary>
        /// Пометить поле как грязное и по необходимости оповестить об этом через сигнал <see cref="PrivateModelChangedSignal"/>
        /// </summary>
        /// <param name="key"></param>
        /// <param name="notify"></param>
        protected void SetKeyDirty(string key, bool notify = true)
        {
            if(DontSendChanges || IsReadonly) return;
            
            Data.AddDirtyKey(key);
            if (notify)
            {
                MessageBroker.Default.Publish(new PrivateModelChangedSignal(DataName, key));
                MessageBroker.Default.Publish(new PushDataSignal());
            }
        }

        protected void OnSetKeyDirty(string key, bool notify = true)
        {
            if (DontSendChanges || IsReadonly) return;
            if (notify)
            {
                MessageBroker.Default.Publish(new PrivateModelChangedSignal(DataName, key));
                MessageBroker.Default.Publish(new PushDataSignal());
            }
        }

        /// <summary>
        /// Получаем поля которые раньше пометили как грязные для отправки на сервер
        /// </summary>
        /// <returns></returns>
        public virtual Dictionary<string, object> GetChanges()
        {
            if (IsReadonly || DontSendChanges) return null;
            return Data.GetDirtyData();
        }
        /// <summary>
        /// Getts all data
        /// </summary>
        /// <returns></returns>
        public virtual Dictionary<string, object> Serialize()
        {
            if (IsReadonly) return null;
            return Data.Serialize();
        }


        /// <summary>
        /// Снять пометку грязный с полей которые отправили на сервер
        /// </summary>
        public virtual void ChangesPushed(List<string> properties)
        {
            if (IsReadonly || DontSendChanges) return;

            Data.RemoveDirty(properties);
        }

        public virtual void Replace(T data)
        {
            Data = data;
        }

        protected void Log(string message)
        {
            _logger.Log(DataName, message, LogLevel.Info, "yellow");
        }
        protected void LogError(string message)
        {
            _logger.Log(DataName, message, LogLevel.Error, "purple");
        }
    }
}