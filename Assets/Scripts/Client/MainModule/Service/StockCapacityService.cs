using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UApp.Client.DataModels.Private;
using UApp.Client.Providers;
using UApp.Client.Utility;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;

namespace UApp.Client.Services
{
    public class StockCapacityService : BaseAsyncBootable, IStockCapacityService
    {
        private IStockModelForService _stockModel;
        private IPublicModelProvider _publicModelProvider;
        private IRuntimeModelProvider _privateModelProvider;
        private IGameManager _gameManager;
        private ICurrencyProvider _itemsProvider;

        protected override List<Type> Dependencies => new List<Type>(base.Dependencies) { typeof(IPublicModelProvider), typeof(IRuntimeModelProvider) };
        public StockCapacityService(
            IPublicModelProvider publicModelProvider,
            IRuntimeModelProvider privateModelProvider,
            ICurrencyProvider baseItemProvider,
            IGameManager gameManager) : base() 
        {
            _itemsProvider = baseItemProvider;
            _publicModelProvider = publicModelProvider;
            _privateModelProvider = privateModelProvider;
            _gameManager = gameManager;
        }

        public override async UniTask InitializeAsync()
        {
            _stockModel = _privateModelProvider.Get<IStockModelForService>();
        }
        public int GetStockMaterialCapacity(string materialId)
        {
            if (materialId == CurrencyName.Energy)
                return 100;
            else if (materialId == CurrencyName.Experience)
                return 100;
            else
                return int.MaxValue;
        }

        /// <summary>
        /// Пересчитать capacity склада, взависимости от Level-а склада
        /// Увеличиваем капасити за каждый прокачаный уровень склада
        /// </summary>
        public int GetStockVolume()
        {
            return CalculateStockVolume(_stockModel.Level);
        }

        public int GetStockLevel()
        {
            return _stockModel.Level;
        }

        /// <summary>
        /// Посчитать capacity склада, взависимости от Level-а склада
        /// </summary>
        public int CalculateStockVolume(int maxLevel)
        {
            return 16;
        }

        /// <summary>
        /// Получить текущею наполненность склада
        /// Важно! Не учитываем наполненность временного склада
        /// </summary>
        public int GetStockFill()
        {
            int fill = 0;
            foreach (var item in _stockModel.Currency)
            {
                fill += GetStockWeight(item.Key) * item.Value;
            }
            return fill;
        }

        /// <summary>
        /// Получить текущею наполненность временного склада
        /// </summary>
        public int GetPendingFill()
        {
            int fill = 0;
            foreach (var item in _stockModel.GetPendingTransactionsSumm())
            {
                fill += GetStockWeight(item.Key) * item.Value;
            }
            return fill;
        }

        /// <summary>
        /// Получить вес материала
        /// То есть, занимает ли текущий материал место на складе
        /// Например: если это софт или хард, то вес у них == 0
        /// А если это гвозди, то вес у них == 1
        /// </summary>
        public int GetStockWeight(string materialId)
        {
            return _itemsProvider.IsViewInStock(materialId) ? 1 : 0;
        }

        /// <summary>
        /// Высчитать, есть ли свободное место на складе, что бы положить текущий материал
        /// </summary>
        public bool HasSpace(string materialId, int count)
        {
            int addWeight = GetStockWeight(materialId) * count;    // GetStockWeight(materialId)  ->  вернет 0 или 1

            int allStockFill = GetStockFill() + GetPendingFill();

            return GetStockVolume() >= (allStockFill + addWeight);
        }

        /// <summary>
        /// Высчитать, есть ли свободное место на складе, что бы положить текущий материал
        /// </summary>
        public bool HasSpace(IEnumerable<KeyValuePair<string, int>> pairs)
        {
            int addWeight = 0;
            foreach (var pair in pairs)
            {
                addWeight += GetStockWeight(pair.Key) * pair.Value;
            }

            if (addWeight == 0) return true;

            int allStockFill = GetStockFill() + GetPendingFill();

            return GetStockVolume() >= (allStockFill + addWeight);
        }

        /// <summary>
        /// Склад гравця переповнений?
        /// </summary>
        /// <returns>поверне істину, якщо склад гравця переповнений матеріалами, і туди бульше все нічого не влізе</returns>
        public bool IsStockFull()
        {
            int allStockFill = GetStockFill() + GetPendingFill();

            return allStockFill >= GetStockVolume();
        }
    }
}
