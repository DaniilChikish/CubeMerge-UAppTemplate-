using System;
using Zenject;

namespace UApp.Core.Managers.Command
{
    public interface ICommandManager : IInitializable, IDisposable
    {
        bool Working { get; }

        T CreateCommandByType<T>(Type type, params object[] args);
    }
}