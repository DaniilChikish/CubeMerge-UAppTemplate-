using UApp.Core.DataModels.Public;
using UApp.Core.Main.Interfaces;
using System.Collections.Generic;

namespace UApp.Client.Controllers.Triggers
{
    /// <summary>
    /// Публичная модель данных триггеров. 
    /// </summary>
    public class TriggersPublicModel : BasePublicModel<TriggersPublicScheme>
    {
        public override string DataName => "triggers";

        /// <summary>
        /// Возвращает список пар (идентифкатор триггера, данные триггера) триггеров, доступных игроку на уровне.
        /// </summary>
        /// <param name="level">Уровениь игрока</param>
        /// <returns></returns>
        public List<KeyValuePair<int, TriggerPublicScheme>> GetByLayer(int level)
        {
            var result = new List<KeyValuePair<int, TriggerPublicScheme>>();
            foreach (var item in Content)
            {
                if (item.Value.Level == level)
                {
                    result.Add(item);
                }
            }
            return result;
        }

        /// <summary>
        /// Доступ к публичным данным триггера по идентификатору
        /// </summary>
        /// <value>Публичные данные триггера</value>
        public TriggerPublicScheme this[int id]
        {
            get
            {
                if (Content.ContainsKey(id))
                {
                    return Content[id];
                }
                return null;
            }
        }
    }
}
