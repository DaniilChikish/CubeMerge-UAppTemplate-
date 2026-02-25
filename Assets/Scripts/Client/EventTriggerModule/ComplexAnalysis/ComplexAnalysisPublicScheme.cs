using UApp.Core.DataModels.Public.Schemes;
using System.Collections.Generic;

namespace UApp.Client.Controllers.Triggers.CSA
{
    /// <summary>
    /// Контейнер параметров
    /// ключ - идентификатор инстанса
    /// значение - набор параметров
    /// </summary>
    public class ComplexAnalysisPublicScheme : Dictionary<int, ComplexAnalysisBlockScheme>, IPublicScheme
    {

    }
    /// <summary>
    /// Схема параметров блока комплексного анализа
    /// </summary>
    public class ComplexAnalysisBlockScheme : IPublicScheme
    {
        /// <summary>
        /// Идентификатор реализации блока анализа
        /// </summary>
        public string AnalysBlockKey;
        /// <summary>
        /// Является ли этот блок антивированным сразу при создании пользователя
        /// </summary>
        public bool ActivatedByDefault;
        /// <summary>
        /// Выполняется ли деактивация перманентно
        /// </summary>
        public bool PermanentDeactivation;
        /// <summary>
        /// Специальные параметры условия
        /// </summary>
        public Dictionary<string, object> AnalysParams;
    }
}
