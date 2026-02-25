using UApp.Core.Main.Interfaces;
using System;
using UnityEngine;
using Utility.Extensions;

namespace UApp.Core.Main
{
    public abstract class BaseWrappedLogger : IWrappedLogger
    {
        public abstract ILogger Logger { get; }
        public LogLevel Level { get; set; }

        public virtual void Log(string message)
        {
            Log("[Debug]", message, LogLevel.Debug);
        }

        public virtual void LogInfo(string tag, string message)
        {
            Log(tag, message, LogLevel.Info);
        }

        public virtual void LogWarning(string tag, string message)
        {
            if (Level <= LogLevel.Warning)
            {
                Logger.LogWarning(tag, message);
            }
        }

        public virtual void LogError(string tag, string message)
        {
            if (Level <= LogLevel.Error)
            {
                Logger.LogWarning(tag, message);
            }
        }

        public virtual void LogException(Exception exception)
        {
            Logger.LogException(exception);
        }

        public virtual void Log(string tag, object message, LogLevel level)
        {
            if (Level <= level)
            {
                Logger.Log(LogType.Log, tag, message);
            }
        }

        public virtual void Log(string tag, string message, LogLevel level, string color)
        {
            if (Level <= level)
            {
                Logger.Log(LogType.Log, tag, message.ColorTag(color));
            }
        }
    }
    public enum LogLevel
    {
        Debug = 0,
        Verbose,
        Info,
        Warning,
        Error,
        Critical
    }
}
