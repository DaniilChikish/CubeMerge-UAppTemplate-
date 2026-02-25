using System.Collections.Generic;
using UnityEngine;

namespace UApp.Client.Models.Public.Schemes
{
    /// <summary>
    /// Контейнер для одной рандомизированной компоненты заказа. Один заказ может иметь несколько таких компенент.
    /// При генерации заказа используется один из материалов в каждой компоненте. 
    /// </summary>
    public class RandomItemRecipePublicScheme
    {
        public List<MinMaxItem> Materials { get; private set; }

        /// <summary>
        /// Парсинг строки рецепта
        /// Ориентировочный вид строки "2:carrot/2-4:sugarcan/"
        /// </summary>
        /// <param name="rawData"></param>
        public RandomItemRecipePublicScheme(string rawData)
        {
            Materials = new List<MinMaxItem>();
            var rawItems = rawData.Split('/');
            foreach (var item in rawItems)
            {
                var pair = item.Split(':');
                if (pair.Length == 2)
                {
                    var count = pair[0].Split('-');

                    int.TryParse(count[0], out int minCount);
                    if (count.Length > 1)
                    {
                        int.TryParse(count[1], out int maxCount);
                        Materials.Add(new MinMaxItem(minCount, maxCount, pair[1]));
                    }
                    else
                        Materials.Add(new MinMaxItem(minCount, minCount, pair[1]));
                }
                else
                {
                    Debug.LogError($"[Reward Template] Can't parse entry {item} in {rawData}");
                }
            }
        }
        public class MinMaxItem
        {
            public readonly string Id;
            public readonly int Min;
            public readonly int Max;
            public MinMaxItem(int min, int max, string item)
            {
                Id = item;
                Min = min;
                Max = max;
            }
        }

        /// <summary>
        /// Основной алгоритм генерации предметов из рецепта
        /// Метод поочередно проходится по каждому элементу рецепта.
        /// Из каждого элемента выбирается один случайный материал. 
        /// После выбора случайного материала он добавляется в выходной список. 
        /// Количество материала берется случайно в пределах заданых для него в рецепте.
        /// </summary>
        /// <param name="items">Словарь награды. Может быть не пустым</param>
        /// <param name="recipe">Рецепт награды. Список наборов предметов из которых берется случайный</param>
        public static void GenerateItems(ref Dictionary<string, int> items, List<RandomItemRecipePublicScheme> recipe)
        {
            foreach (var item in recipe)
            {
                var index = UnityEngine.Random.Range(0, item.Materials.Count);
                if (items.ContainsKey(item.Materials[index].Id))
                {
                    items[item.Materials[index].Id] += UnityEngine.Random.Range(item.Materials[index].Min, item.Materials[index].Max + 1);
                }
                else
                {
                    items.Add(item.Materials[index].Id, UnityEngine.Random.Range(item.Materials[index].Min, item.Materials[index].Max + 1));
                }
            }
        }
        /// <summary>
        /// Основной алгоритм генерации предметов из рецепта
        /// Метод поочередно проходится по каждому элементу рецепта.
        /// Из каждого элемента выбирается один случайный материал. 
        /// После выбора случайного материала он добавляется в выходной список. 
        /// Количество материала берется случайно в пределах заданых для него в рецепте.
        /// </summary>
        /// <param name="recipe">Рецепт награды. Список наборов предметов из которых берется случайный</param>
        public static Dictionary<string, int> GenerateItems(List<RandomItemRecipePublicScheme> recipe)
        {
            var items = new Dictionary<string, int>();
            if (recipe != null)
                foreach (var item in recipe)
                {
                    var index = UnityEngine.Random.Range(0, item.Materials.Count);
                    items.Add(item.Materials[index].Id, UnityEngine.Random.Range(item.Materials[index].Min, item.Materials[index].Max + 1));
                }
            return items;
        }

        public KeyValuePair<string, int> GenerateItem()
        {
            var index = UnityEngine.Random.Range(0, this.Materials.Count);
            return new KeyValuePair<string, int>(this.Materials[index].Id, UnityEngine.Random.Range(this.Materials[index].Min, this.Materials[index].Max + 1));
        }
    }
}