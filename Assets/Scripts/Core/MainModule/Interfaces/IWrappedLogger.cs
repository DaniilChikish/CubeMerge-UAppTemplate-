using System;
using UnityEngine;

namespace UApp.Core.Main.Interfaces
{
    public interface IWrappedLogger
    {
        LogLevel Level { get; set; }
        void Log(string tag, object message, LogLevel level = LogLevel.Verbose);
        void Log(string tag, string message, LogLevel level, string color);
        void Log(string message);
        void LogInfo(string tag, string message);
        void LogWarning(string tag, string message);
        void LogError(string tag, string message);
        void LogException(Exception exception);
    }
}
