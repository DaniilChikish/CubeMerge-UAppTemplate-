using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UApp.Client.DataModels.Private;
using UApp.Client.Managers;
using UApp.Client.Models.Public;
using UApp.Client.Models.Public.Schemes;
using UApp.Client.UI.Components;
using UApp.Client.Utility;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Main;
using UnityEngine;
using Utility;

namespace UApp.Client.Providers
{
    /// <summary>
    /// Провайдер для генерации наград из шаблонов для сундуков и прочего
    /// Для использования нужно вызвать метод GenerateCurrencyReward и передать в него идентификатор шаблона награды.
    /// </summary>
    public class RewardTemplateProvider : BaseAsyncBootable, IRewardTemplateProvider
    {
        private IRuntimeModelProvider _privateModelProvider;
        private IStockManager _stockManager;
        private IPublicModelProvider _publicModelProvider;
        private PlayerModel _playerModel;
        private RewardTemplatePublicModel _rewardTeplatePublicModel;
        private IItemProvider _itemProvider;

        protected override List<Type> Dependencies => new List<Type> { typeof(ISyncManager) };
        public RewardTemplateProvider(
            IRuntimeModelProvider privateModelProvider,
            IPublicModelProvider publicModelProvider,
            IStockManager stockManager 
            ) : base()
        {
            _publicModelProvider = publicModelProvider;
            _privateModelProvider = privateModelProvider;
            _stockManager = stockManager;
        }

        public override async UniTask InitializeAsync()
        {
            _rewardTeplatePublicModel = _publicModelProvider.Get<RewardTemplatePublicModel>();
            _playerModel = _privateModelProvider.Get<PlayerModel>();
        }

        #region Currency reward

        /// <summary>
        /// Процесс генерации награды .
        /// Сперва генерируется награда из основного рецепта случайных предметов награды.
        /// После этого к ним добавляются слуйные предметы из опционального списка предметов награды.
        /// Формируется список множителей для каждого элемента полученого спика.
        /// Если есть список переопределний для списка множителей, применяется переопределение.
        /// Из словаря и списка множителей предметов формируется итоговый списак
        /// </summary>
        /// <param name="id">Идентификатор рецепта награды</param>
        /// <param name="seed">Зерно генератора</param>
        /// <returns></returns>
        public IEnumerable<KeyValuePair<string, int>> GenerateCurrencyReward(string id, int seed = 0)
        {
            var reward = new Dictionary<string, int>();

            if (_rewardTeplatePublicModel == null)
                return null;

            var scheme = _rewardTeplatePublicModel.Find(id);

            if (scheme == null)
            {
                Debug.LogError($"Reward template {id} not found");
                return null;
            }

            if (seed != 0)
                UnityEngine.Random.InitState(seed);

            //генерация статической награды
            if (scheme.MainItems != null)
                GenerateMain(ref reward, scheme.MainItems);

            if (scheme.RandomItems != null)
                if (scheme.ElementsDropRate == null)
                {
                    GenerateMain(ref reward, scheme.RandomItems);
                }
                else
                {
                    GenerateCustom(ref reward, scheme.RandomItems, scheme.ElementsDropRate);
                }

            var scaleFactrosPower = _playerModel.Progress.Level / scheme.ScaleLevelFrequency;
            var scalefactors = FormScaleFactors(reward, scheme.DefaultScaleFactor, scaleFactrosPower);

            if (scheme.ItemsScaleFactor != null)
                OverrideScaleFactors(ref scalefactors, scheme.ItemsScaleFactor, scaleFactrosPower);

            ApplyScaleFactor(ref reward, scalefactors);

            if (reward.ContainsKey(CurrencyName.Soft))
            {
                reward[CurrencyName.Soft] = Mathf.CeilToInt(reward[CurrencyName.Soft] / 5f) * 5;
            }

            UnityEngine.Random.InitState((int)DateTime.Now.Ticks);
            return reward.ToList();
        }

        /// <summary>
        /// Получить список наград из строки заранее неизвестного формата, на самом деле ожидается 2 варианта:
        /// 1. строка-ключ для rewardstemplate конфига
        /// 2. строка вида "1:abc,2:bcd"
        /// </summary>
        /// <param name="rewardStr">строка с наградой</param>
        /// <param name="seed"></param>
        /// <returns></returns>
        public IEnumerable<KeyValuePair<string, int>> GetRewardFromUnspecifiedString(string rewardStr, int seed = 0)
        {
            return rewardStr.Contains(":")
                ? RawDataConverter.ToStringIntPairs(rewardStr)
                : GenerateCurrencyReward(rewardStr, seed);
        }

        /// <summary>
        /// Основной алгоритм генерации предметов из рецепта
        /// Метод поочередно проходится по каждому элементу рецепта.
        /// Из каждого элемента выбирается один случайный материал. 
        /// После выбора случайного материала он добавляется в выходной список. 
        /// Количество материала берется случайно в пределах заданых для него в рецепте.
        /// </summary>
        /// <param name="reward">Словарь награды. Может быть не пустым</param>
        /// <param name="recipe">Рецепт награды. Список наборов предметов из которых берется случайный</param>
        private void GenerateMain(ref Dictionary<string, int> reward, List<RandomItemRecipePublicScheme> recipe)
        {
            RandomItemRecipePublicScheme.GenerateItems(ref reward, recipe);
        }

        /// <summary>
        /// Алгоритм генерации предметов с учетом количества выпадающих предметов
        /// Метод поочередно проходится по каждому элементу рецепта.
        /// Из каждого элемента делает столько попыток выбрать один материал, сколько указано в списке количества выпадающих предметов. 
        /// После выбора случайного материала он добавляется в выходной список. 
        /// Количество материала берется случайно в пределах заданых для него в рецепте.
        /// </summary>
        /// <param name="reward">Словарь награды. Может быть не пустым</param>
        /// <param name="recipe">Рецепт награды. Список наборов предметов из которых берется случайный</param>
        /// <param name="dropRate">Список с количеством предметов которые бурутся из каждого элемента рецепта</param>
        protected void GenerateCustom(ref Dictionary<string, int> reward, List<RandomItemRecipePublicScheme> recipe, List<int> dropRate)
        {
            for (int i = 0; i < recipe.Count; i++)
            {
                for (int j = 0; j < dropRate[i]; j++)
                {
                    var entry = recipe[i].Materials.SelectRandom();
                    var index = recipe[i].Materials.IndexOf(entry);
                    if (reward.ContainsKey(recipe[i].Materials[index].Id))
                    {
                        reward[recipe[i].Materials[index].Id] += UnityEngine.Random.Range(recipe[i].Materials[index].Min, recipe[i].Materials[index].Max + 1);
                    }
                    else
                    {
                        reward.Add(recipe[i].Materials[index].Id, UnityEngine.Random.Range(recipe[i].Materials[index].Min, recipe[i].Materials[index].Max + 1));
                    }
                }
            }
        }

        /// <summary>
        /// Формирование списка множителей для предметов
        /// Поочередно проходим по словарю предметов награды.
        /// Для каждого предмета в награде создается елемент в словаре множителей со значением по умочанию возведенным в указанную степень.
        /// </summary>
        /// <param name="reward">Словарь предметов награды</param>
        /// <param name="defaultScaleFactor">Множитель количества по умолчанию</param>
        /// <param name="power">Степень в которую возводится множитель</param>
        /// <returns>Словарь с множителями для каждого предмета в награде</returns>
        protected Dictionary<string, float> FormScaleFactors(Dictionary<string, int> reward, float defaultScaleFactor, int power)
        {
            var scale = Mathf.Pow(defaultScaleFactor, power);
            var output = new Dictionary<string, float>();
            foreach (var item in reward.Keys)
            {
                output.Add(item, scale);
            }
            return output;
        }

        /// <summary>
        /// Переопределение множителей для предметов
        /// Поочередно проходим списку переопределяемых множителей.
        /// По ключу перезаписываем значение в словаре множителей значением из списка переопределенных.
        /// </summary>
        /// <param name="scalefactors">Словарь с множителями для каждого предмета в награде</param>
        /// <param name="itemsScaleFactor">Список пеопределяемых множителей для предметов</param>
        protected void OverrideScaleFactors(ref Dictionary<string, float> scalefactors, List<KeyValuePair<string, float>> itemsScaleFactor, int power)
        {
            foreach (var factor in itemsScaleFactor)
            {
                scalefactors[factor.Key] = Mathf.Pow(factor.Value, power);
            }
        }

        public bool Exist(string id) => _rewardTeplatePublicModel.Content.Exists(x => x.Id == id);



        /// <summary>
        /// Применения множителей к количеству предметов
        /// Поочередно проходим по словарю предметов награды.
        /// Умножием значения количества предметов в награде на множитель для этого предмета.
        /// </summary>
        /// <param name="reward">Словарь предметов награды</param>
        /// <param name="scalefactors">Множители для предметов награды</param>
        private void ApplyScaleFactor(ref Dictionary<string, int> reward, Dictionary<string, float> scalefactors)
        {
            string[] buffer = new string[reward.Keys.Count];
            reward.Keys.CopyTo(buffer, 0);

            for (int i = 0; i < buffer.Length; i++)
            {
                reward[buffer[i]] = Mathf.FloorToInt(reward[buffer[i]] * scalefactors[buffer[i]]);
            }
        }

        #endregion

        public IEnumerable<UnifiedStockableItemView> GiveReward(string id, string mechanikTag, int seed = 0)
        {
            var output = new List<UnifiedStockableItemView>();
            var currency = GenerateCurrencyReward(id, seed);
            _stockManager.AddCurrencyAsReward(currency, mechanikTag);
            foreach (var entry in currency)
            {
                output.Add(UnifiedStockableItemView.CurrencyItemView(entry.Key, entry.Value));
            }
            return output;
        }

        public IEnumerable<UnifiedStockableItemView> GiveReward(string id, float countMultiplier, string mechanikTag, int seed = 0)
        {
            var output = new List<UnifiedStockableItemView>();
            var currency = new Dictionary<string, int>(GenerateCurrencyReward(id, seed));

            for (int i = 0; i < currency.Count; i++)
            {
                var element = currency.ElementAt(i);
                currency[element.Key] = (int)(element.Value * countMultiplier);
            }

            _stockManager.AddCurrencyAsReward(currency, mechanikTag);

            foreach (var entry in currency)
            {
                output.Add(UnifiedStockableItemView.CurrencyItemView(entry.Key, (int)(entry.Value * countMultiplier)));
            }
            return output;
        }

        public IEnumerable<UnifiedStockableItemView> GenerateRewardPreviev(string id, int seed = 0)
        {
            var output = new List<UnifiedStockableItemView>();
            var currency = GenerateCurrencyReward(id, seed);

            foreach (var entry in currency)
            {
                output.Add(UnifiedStockableItemView.CurrencyItemView(entry.Key, entry.Value));
            }
            return output;
        }

        /// <summary>
        /// Проверка шаблонов наград на правильность.
        /// </summary>
        private void CheckModel()
        {
            foreach (var item in _rewardTeplatePublicModel.Content)
            {
                try
                {
                    GenerateCurrencyReward(item.Id, 0);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Treasure {item.Id} Generation error: {e}");
                }
            }
        }
    }
}