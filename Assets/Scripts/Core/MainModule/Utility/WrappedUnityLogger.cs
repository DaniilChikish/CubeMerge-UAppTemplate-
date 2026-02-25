using UnityEngine;

namespace UApp.Core.Main
{
    public class WrappedUnityLogger : BaseWrappedLogger
    {
        public override ILogger Logger => Debug.unityLogger;
        public WrappedUnityLogger() : base() {
            Level = LogLevel.Warning;
        }
    }
}

