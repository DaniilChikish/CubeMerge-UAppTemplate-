using UApp.Core.Main.Interfaces;
using System.Collections.Generic;
using Zenject;
using Utility.Extensions;

namespace UApp.Core.DataModels.Private
{
    /// <summary>
    /// Класс, следящий за ощередью сохранения приватных моделей. Чтобы не делать каждую приватную модель ITickable
    /// сделан этот класс. Модели сохраняются параллельно не зависимо друг от друга. 
    /// Класс реализует отложенное сохранение, используется задержка в 12 кадров (примерно 200 мс), чтобы в случае, 
    /// если приходит много запросов на сохранение одной и той же модели, сохраняли только раз. 
    /// </summary>
    public class SavingScheduler : ITickable
    {
        /// <summary>
        /// Очередь моделей для сохранения
        /// </summary>
        /// <typeparam name="IPrivateModel"></typeparam>
        /// <returns></returns>
        private List<IPrivateModel> _models = new List<IPrivateModel>();

        private int _delay = 12;

        /// <summary>
        /// Добавление ммоделей в список на сохранение
        /// </summary>
        /// <param name="model"></param>
        public void Push(IPrivateModel model)
        {
            if (!_models.Contains(model))
            {
                _models.Add(model);
            }
        }

        /// <summary>
        /// Метод каждый тик проверяет наличие моделей на сохранение на девайс и реализует задержку в 12 кадров перед сохранением.
        /// </summary>
        public void Tick()
        {
            if (_models.Count > 0)
            {
                for (var i = 0; i < _models.Count; i++)
                {
                    var model = _models[i];
                    model.Tick++;
                    if (model.Tick >= _delay && model.SaveLock == false) //200 ms
                    {
                        _models.RemoveAt(i);
                        i--;
                        model.Tick = 0;
                        model.SaveAsync().WrapErrors();
                    }
                };
            }
        }
    }
}