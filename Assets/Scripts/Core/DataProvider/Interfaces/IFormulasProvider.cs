using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;

namespace UApp.Core.Providers
{
    public interface IFormulasProvider
    {
        /// <summary>
        /// Время (ожидания) конвертировать в цену (ускорения)
        /// time - время указать в секундах
        /// </summary>
        int GetSpeedUpCost(int time);
    }

    public interface IFormulasProvider<Targ, Tvalue>
    {
        /// <summary>
        /// Получить обсчитанное значение
        /// </summary>
        Tvalue GetEvaluate(Targ arg);
    }

    /// <summary>
    /// Реализация формул провайдера где для Targ аргумента 
    /// обсчитывается Tvalue результат скейла
    /// (Используется, например, для скейла уровня, цены, очей и тд)
    /// Generic для того чтобы можно было подставлять разные типы (float/int..)
    /// </summary>
    public class DiapasoneFormulaProvider<Targ, Tvalue> : IFormulasProvider<Targ, Tvalue>
    {
        /// <summary>
        /// Диапазон зеачений (дискретных)
        /// </summary>
        public Dictionary<Targ, Tvalue> DiapasonData;
        /// <summary>
        /// Реализованная закэшировання кривая, от котороый будут браться значения
        /// </summary>
        private AnimationCurve _cachedCurve;

        public DiapasoneFormulaProvider()
        {
        }

        [OnSerialized]
        private void OnSerialized(StreamingContext context)
        {
            SetupDiapason(DiapasonData);
        }

        public DiapasoneFormulaProvider(Dictionary<Targ, Tvalue> setDiapasonData)
        {
            SetupDiapason(setDiapasonData);
        }

        public void SetupDiapason(Dictionary<Targ, Tvalue> setDiapasonData)
        {
            DiapasonData = setDiapasonData;
            _cachedCurve = DictionaryExtension.GetAnimationCurve(DiapasonData);
        }

        /// <summary>
        /// Получить обсчитанное значение
        /// </summary>
        public Tvalue GetEvaluate(Targ arg)
        {
            float value = _cachedCurve.Evaluate(Convert.ToSingle(arg));
            return (Tvalue)(object)value;
        }
    }

    public static class DictionaryExtension
    {
        /// <summary>
        /// Генерация кривой по Dictionary<Targ, Tvalue> значений (диапазонов/точек)
        /// </summary>
        public static AnimationCurve GetAnimationCurve<Targ, Tvalue>(Dictionary<Targ, Tvalue> diapasonData)
        {
            Keyframe[] keyFrames = diapasonData.Select(x => new Keyframe(Convert.ToSingle(x.Key), Convert.ToSingle(x.Value))).ToArray();
            return new AnimationCurve(keyFrames);
        }
    }
}


