using System.Collections.Generic;

namespace UApp.Core.DataModels.Signals
{
    /// <summary>
    /// Сигнал для отправки измененных данных на сервер
    /// </summary>
    public class PushDataSignal
    {
        /// <summary>
        /// Список моделей, которые стоит отправить, если параметр пустой, то отправляется все, что изменилось
        /// </summary>
        public List<string> Filter;
    }

    /// <summary>
    /// Сигнал для отправки запроса на сервер для получения изменненых данных, пока игрок не играл.
    /// </summary>
    public class PullDataSignal
    {

    }

    /// <summary>
    /// Сигнал, что данные успешно ушли на сервер
    /// </summary>
    public class PushDataSuccessSignal
    {
    }

    /// <summary>
    /// Сигнал, что локальные данные успешно смержились с данными, пришедшими с сервера
    /// </summary>
    public class PullDataSuccessSignal
    {
    }

    /// <summary>
    /// Поле в приватной модели изменилось
    /// </summary>
    public class PrivateModelChangedSignal
    {
        public readonly string ModelName;
        public readonly string Key;

        public PrivateModelChangedSignal(string modelName, string key)
        {
            ModelName = modelName;
            Key = key;
        }
    }
}
