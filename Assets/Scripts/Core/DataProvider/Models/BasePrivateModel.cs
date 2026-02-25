using Cysharp.Threading.Tasks;
using UApp.Core.Providers;
using UApp.Core.DataModels.Parsers;
using UApp.Core.DataModels.Private.Schemes;
using UApp.Core.DataModels.Signals;
using UApp.Core.Main.Interfaces;
using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using Utility.Extensions;
using Zenject;

namespace UApp.Core.DataModels.Private
{
    /// <summary>
    /// Базовый класс приватной модели. Приватная модель хранит в себе приватные данные, то есть те данные, которые генерирует игрок.
    /// Модель умеет сохранять/считывать данные на/с устройства пользователя. 
    /// Приватными моделями управляет <see cref="BaseRuntimeModelProvider"/>
    /// </summary>
    /// <typeparam name="T">Модель работает в связке с схемой <see cref="BasePrivateModelScheme"/></typeparam>
    public abstract class BasePrivateModel<T> : IPrivateModel where T : BasePrivateModelScheme, new()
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
        [Inject] protected IWrappedLogger logger;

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


        public BasePrivateModel()
        {
            IsReadonly = false;
            SaveLock = false;
            Tick = 0;
        }
        public BasePrivateModel(bool isReadonly, bool dontSendChanges = false)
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
            SaveAsync(false).WrapErrors();
        }

        public virtual async UniTask<bool> ReadAsync()
        {
            Data = new T();
            Dictionary<string, object> saveData = null;
            try
            {
                saveData = await BinaryParser.DeserializeAsync(MainConfig.PrivateDataPath, FileName);
            }
            catch (Exception e)
            {
                logger.LogError($"Private data - {DataName}", $"Read binary fail with exception - {e.Message}");
            }

            if (saveData == null)
            {
                return false;
            }

            Data.Deserialize(saveData);
            saveData.Clear();
            return true;
        }

        public virtual async UniTask SaveAsync(bool pushSignal = true)
        {
            if (IsReadonly) return;

            if (Data == null) return;

            /*if (SaveLock)
            {
                if (SROptions.Current.ExtendedLogHTTP)
                    Debug.Log($"<color=yellow>Data saved blocked for: {DataName}</color>");
                await UniTask.WaitWhile(() => SaveLock);
            }

            SaveLock = true;*/

            BinaryParser.Serialize(Data.Serialize(), MainConfig.PrivateDataPath, FileName);
            //SaveLock = false;

            if (MainConfig.DebugOptions.ExtendedLogHTTP)
                logger.Log(DataName, $"<color=yellow>Data saved: {DataName}</color>", Main.LogLevel.Verbose);

            if (pushSignal)
                MessageBroker.Default.Publish(new PushDataSignal());

            Tick = 0;
        }

        /// <summary>
        /// Сохранить модель через небольшую задержку
        /// Если вызвать несколько раз с промежутком меньше чем задержка то запишет на диск только 1 раз
        /// </summary>
        public void DelaySave()
        {
            if (MainConfig.DebugOptions.ExtendedLogHTTP)
                logger.Log(DataName, $"<color=yellow>Save request: {DataName}</color>", Main.LogLevel.Verbose);
            Tick = 0;
            SaveAsync().Forget();
        }

        /// <summary>
        /// Обновляем данные пришедшие с сервера
        /// </summary>
        /// <param name="inData"></param>
        public virtual UniTask Merge(Dictionary<string, object> inData)
        {
            if (Data == null)
            {
                logger.LogError(DataName, $"Merge not inited document! {GetType()}");
                return default;
            }

            //предполагаем что нам приходят только измененные поля и заменяем их у нас
            Data.Deserialize(inData);

            SaveAsync(false).WrapErrors();
            return default;
        }

        /// <summary>
        /// Пометить поле как грязное и по необходимости оповестить об этом через сигнал <see cref="PrivateModelChangedSignal"/>
        /// </summary>
        /// <param name="key"></param>
        /// <param name="notify"></param>
        protected void SetKeyDirty(string key, bool notify = false)
        {
            if(DontSendChanges) return;
            
            Data.AddDirtyKey(key);
            if (notify)
                MessageBroker.Default.Publish(new PrivateModelChangedSignal(DataName, key));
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
        /// Снять пометку грязный с полей которые отправили на сервер
        /// </summary>
        public virtual void ChangesPushed(List<string> properties)
        {
            if (IsReadonly || DontSendChanges) return;

            Data.RemoveDirty(properties);
            SaveAsync(false).WrapErrors();
        }

        public virtual void Replace(T data)
        {
            Data = data;
        }

        public bool FileExists()
        {
            return BinaryParser.FileExists(MainConfig.PrivateDataPath, FileName);
        }
    }
}