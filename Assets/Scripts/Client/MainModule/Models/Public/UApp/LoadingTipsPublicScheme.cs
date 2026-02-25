using UApp.Core.DataModels.Public.Schemes;
using System;
using System.Collections.Generic;

namespace UApp.Client.DataModels.Public
{
    /// <summary>
    /// Схема данных с подсказками, которые будут отображатся во время загрузки игры
    /// </summary>
    [Serializable]
    public class LoadingTipsPublicScheme: Dictionary<int, LoadingTipsData>, IPublicScheme
    {
        
    }

    [Serializable]
    public class LoadingTipsData
    {
        public string text;
    }
}

