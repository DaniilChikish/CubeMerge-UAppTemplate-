using System;
using UApp.Core.UI.Windows.Controllers;
using UnityEngine;
using Utility;

namespace UApp.Client.UI.Windows
{
    /// <summary>
    /// Базовый контроллер окна рестарта игры
    /// </summary>
    public class BaseAppRestartWindowController : BaseWindowController<BaseAppRestartWindowController.Params>
    {
        public const string PrefabName = "AppRestartWindow";
        
        public enum ViewModes
        {
            TechnicalWork,
            CriricalError
        }

        [Space(10)]
        [SerializeField] protected SerializableDictionary<ViewModes, ViewModeParams> viewModeParams;

        [Serializable]
        public class ViewModeParams
        {
            public string TitleKey;
            public string MessageKey;
            public string Icon;
        }
        
        public class Params : BaseWindowParams
        {
            public ViewModes ViewMode;
        }
    }
}
