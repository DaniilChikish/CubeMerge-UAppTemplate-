using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UApp.Core.Main.Signals
{
    public class GameeventParamsContainer : Dictionary<EventParams, object>
    {
        /// <summary>
        /// Добавление параметров с задаными значениями.
        /// </summary>
        /// <param name="param"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public new GameeventParamsContainer Add(EventParams param, object value)
        {
            base.Add(param, value);
            return this;
        }
        public GameeventParamsContainer AddParams(List<KeyValuePair<EventParams, object>> signalParams)
        {
            foreach (var item in signalParams)
            {
                this.Add(item.Key, item.Value);
            }
            return this;
        }
        public T GetParam<T>(EventParams param)
        {
            if (this.ContainsKey(param))
                return (T)this[param];
            else
                return default(T);
        }
        public object GetFirstParam()
        {
            if (this.Count > 0)
                return this.First().Value;
            else
                return default;
        }

        public Dictionary<string, object> GetAllToString()
        {
            var output = new Dictionary<string, object>();
            foreach (var item in this)
            {
                output.Add(item.Key.ToString(), item.Value);
            }
            return output;
        }

        public override string ToString()
        {
            var str = new StringBuilder();
            foreach (var param in this)
            {
                str.Append($"\n\r {param.Key} = {param.Value}");
            }
            return str.ToString();
        }
    }
    public enum EventParams
    {
        none,
        /// <summary>
        /// Идентификатор - базовое свойство уникальной сущности (string/int)
        /// </summary>
        ID,
        /// <summary>
        /// Количество сущностей (int)
        /// </summary>
        Amount,
        /// <summary>
        /// Текущие состояние сущности
        /// </summary>
        State,
        /// <summary>
        /// Стадия - числовая характеристика состояния сущности (int)
        /// </summary>
        Stage,
        /// <summary>
        /// Тип сущности(предмета или юнита)
        /// </summary>
        Type,

        /// <summary>
        /// Язык (string)
        /// </summary>
        Language,
        /// <summary>
        /// Текущее серверное время
        /// </summary>
        Time,
        /// <summary>
        /// Текущий уровень игрока (int)
        /// </summary>
        Level,
        /// <summary>
        /// Идентификатор игрока (int)
        /// </summary>
        UserID,
        /// <summary>
        /// Имя игрока (string)
        /// </summary>
        PlayerName,

        /// <summary>
        /// Токен товара покупки
        /// </summary>
        Token,
        /// <summary>
        /// Квитанция транзакции покупки (string)
        /// </summary>
        Receipt,
        /// <summary>
        /// Сумма транзакции покупки (float)
        /// </summary>
        Price,
        /// <summary>
        /// Код валюты транзакции покупки (string)
        /// </summary>
        CurrencyISO,

        /// <summary>
        /// Условный идентификатор игровой механики (string)
        /// </summary>
        Mechanick,

        /// <summary>
        /// Потраченные предметы (при крафте/выполнении заказа) (list)
        /// </summary>
        ItemsSpent,
        /// <summary>
        /// Полученные предметы (при крафте/выполнении заказа) (list)
        /// </summary>
        ItemsGet,

        /// <summary>
        /// Координаты в мире или на сетке
        /// </summary>
        Position,
        /// <summary>
        /// Уникальный идентификатор екземпляра сущности
        /// </summary>
        Instance,

        /// <summary>
        /// Дополнительные значения перечисления при невозможности использовати один из основных
        /// Суть и значение определяются контекстом происходящего события
        /// </summary>
        OptionParamA,
        OptionParamB,
        OptionParamC
    }
}
