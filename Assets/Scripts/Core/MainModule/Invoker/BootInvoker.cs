using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cysharp.Threading.Tasks;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Notifiers;
using UApp.Core.Main.Signals;
using UniRx;
using UnityEngine;
using Utility.Extensions;
using Zenject;

namespace UApp.Core.MainModule.Invoker
{

    /// <summary>
    /// Перечень состояний загружаемого типа в BootInvoker
    /// </summary>
    public enum BootState
    {
        Wait,
        Initializing,
        Initialized,
        Error
    }

    /// <summary>
    /// Класс-помощник, содержит информацию о регистрируемом типе в BootInvoker
    /// </summary>
    public class BootRegisteredType
    {
        public Type RegisteredType;
        public List<Type> Dependencies;
        public IAsyncBootable TypeRef;
        public BootState BootState;
        public float LoadingWeight;
    }


    /// <summary>
    /// Класс реализует ассинхронную инициализацию классов, учитывая их зависимости от других классов.
    /// Применяется при начальной загрузки игры, когда нужно параллельно или в определенной последовательности
    /// загрузить начальные классы.
    /// Чтобы сделать класс загружаемым через BootInvoker, необходимо расширить класс интерфейсом IAsyncBootable и
    /// и сфайрить сигнал BootRegistrationSignal
    /// </summary>
    public class BootInvoker : IInitializable, IDisposable
    {
        private IWrappedLogger _logger;

        /// <summary>
        /// Регистр загружаемых классов
        /// </summary>
        private readonly List<BootRegisteredType> _register = new List<BootRegisteredType>();
        private LoadingStatusObserver _observer;
        private bool _awaiterLock = true;
        private List<IDisposable> _disposables = new List<IDisposable>();

        public BootInvoker(DiContainer diContainer, IWrappedLogger logger)
        {
            _logger = logger;
        }

        public void Initialize()
        {
            MessageBroker.Default.Receive<BootRegistrationSignal>().Subscribe(OnRegisterItem).AddTo(_disposables);
            _observer = new LoadingStatusObserver(_register);
            RegistrationAwaiter().WrapErrors();
        }
        private async UniTask RegistrationAwaiter()
        {
            await UniTask.DelayFrame(20);
            _awaiterLock = false;
            BootStatusCheck();
        }

        private bool BootStatusCheck()
        {
            //заинитился последний айтем
            if (_register.All(item => item.BootState == BootState.Initialized || item.BootState == BootState.Error))
            {
                _logger.Log("[BootInvoker]", "Initialize Registered Items complete", Main.LogLevel.Critical);
                _observer.OnLoadingComplete();
                MessageBroker.Default.Publish(new GameStartedSignal()); 
                return true;
            }
            return false;
        }
        /// <summary>
        /// Регистрирует загружаемый айтем. 
        /// </summary>
        private void OnRegisterItem(BootRegistrationSignal args)
        {
            var state = BootState.Wait;
            foreach (var type in args.Dependencies)
            {
                if (!typeof(IAsyncBootable).IsAssignableFrom(type))
                {
                    _logger.LogError($"[BootInvoker]", $"'{args.TypeRef}' have wrong dependency from '{type}'. Must be inherited from '{typeof(IAsyncBootable)}'");
                    state = BootState.Error;
                }
            }
            var newItem = new BootRegisteredType()
            {
                RegisteredType = args.TypeRef.GetType(),
                Dependencies = args.Dependencies,
                TypeRef = args.TypeRef,
                BootState = state,
                LoadingWeight = args.TypeRef.LoadingWeight
            };
            _register.Add(newItem);
            if (HasInitedDependencies(newItem.Dependencies))
                InitializeRegisteredItems(newItem).WrapErrors();
        }

        public void Dispose()
        {
            foreach (var item in _disposables)
            {
                item.Dispose();
            }
            _disposables.Clear();
        }

        /// <summary>
        /// В цикле пробует запустить еще неинициализированные классы. 
        /// </summary>
        private async UniTask InitializeRegisteredItems(BootRegisteredType item)
        {
            _logger.LogInfo($"[BootInvoker]", "InitializeRegisteredItems call " + Time.realtimeSinceStartup);
            await TryInitializeAsync(item);

            var next = _register.Where(item => item.BootState == BootState.Wait && HasInitedDependencies(item.Dependencies));
            do
            {
                //инициализируем объекты, зависимости которых уже загрузились
                if (next.Any())
                {
                    var tasks = next.Select(x => TryInitializeAsync(x)).ToArray();
                    await UniTask.WhenAll(tasks);
                }
                next = _register.Where(item => item.BootState == BootState.Wait && HasInitedDependencies(item.Dependencies));
            } while (next.Any());
            if (!_awaiterLock)
                BootStatusCheck();
        }

        /// <summary>
        /// Пробует ассинхронно инициализировать класс. Если класс был уже инициализирован или инициализируется, 
        /// то пропускает данный класс. 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async UniTask TryInitializeAsync(BootRegisteredType item)
        {
            if (item.BootState == BootState.Wait && HasInitedDependencies(item.Dependencies))
            {
                _logger.Log(item.RegisteredType.Name, $"\t{Time.realtimeSinceStartup}\t Try to Initialize");
                item.BootState = BootState.Initializing;
                try
                {
                    await item.TypeRef.InitializeAsync();
                    item.TypeRef.MakeInitialised();
                    item.BootState = BootState.Initialized;
                    item.TypeRef = null;
                    _logger.Log(item.RegisteredType.Name, $"\t{Time.realtimeSinceStartup}\t Initialized");
                }
                catch (Exception exception)
                {
                    item.BootState = BootState.Error;
                    _logger.LogException(exception);
                }
            }
        }


        private bool HasInitedDependencies(List<Type> dependencies)
        {
            if (dependencies == null || dependencies.Count == 0)
                return true;

            return dependencies.All(dependecy => _register.Any(
                item => item.BootState == BootState.Initialized && dependecy.IsAssignableFrom(item.RegisteredType))
            );
        }

        public void PrintCurrentBootStatus()
        {
            var str = new StringBuilder("Boot status:");
            foreach (var entry in _register)
            {
                str.Append($"\n\r {entry.RegisteredType.Name} : {entry.BootState}{(HasInitedDependencies(entry.Dependencies)?"":PrintNotInitedDependency(entry.Dependencies))}");
            }
            str.Append("\n\r:\tEND");
            _logger.Log("[BootInvoker]", str.ToString(), Main.LogLevel.Critical, "#00FFFF");
        }
        private string PrintNotInitedDependency(List<Type> dependencies)
        {
            var str = new StringBuilder(" :");
            foreach (var entry in dependencies)
            {
                if (!_register.Any(item => item.BootState == BootState.Initialized && entry.IsAssignableFrom(item.RegisteredType)))
                {
                    str.Append($" {entry.Name}");
                }
            }
            return str.ToString();
        }
    }
}