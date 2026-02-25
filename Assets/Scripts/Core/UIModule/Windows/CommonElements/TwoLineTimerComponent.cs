using UApp.Core.UI.Components;
using System;
using TMPro;
using UnityEngine;

namespace UApp.Core.UI.Windows.Components
{
    /// <summary>
    /// Двурядний двусекційний таймер.
    /// В першій лінії йде час цифрами завжди з двох блоків розділеними : у вигляді 00:00
    ///     якщо час менше ніж година то там відображаються хвилини і секунди, якщо година і більше то години і хвилини
    /// В другій лінії знаходяться два текстових елементи. вони знаходяться чітко під секціями з цифрами
    ///     текст показує що секція відображає, години хвилини чи секунди.
    /// 
    /// </summary>
    public class TwoLineTimerComponent : MonoBehaviour
    {
        /// <summary>
        /// час цифрами завжди з двох блоків розділеними : у вигляді 00:00
        /// </summary>
        [SerializeField] private TextMeshProUGUI timeText;
        /// <summary>
        /// текст під першою секцією цифр. показує год або хв
        /// </summary>
        [SerializeField] private BindLocale text1;
        /// <summary>
        /// текст під другою секцією цифр. показує хв або сек
        /// </summary>
        [SerializeField] private BindLocale text2;

        /// <summary>
        /// Встановити час
        /// </summary>
        /// <param name="time">час в секундах</param>
        public void SetTime(int time)
        {
            var ts = TimeSpan.FromSeconds(time);

            var h = ts.Hours + ts.Days * 24;
            var m = ts.Minutes;

            ////якщо годин більше 0 то не відображаємо секунди. і якщо секунд більше 0 то додаємо 1 хвилину
            //if (h > 0 && ts.Seconds > 0)
            //    m++;
                
            var result = string.Empty;
            
            if (h > 0)
                result = $"{h:00}:";
            result += $"{m:00}";
            if (h <= 0)
                result += $":{ts.Seconds:00}";

            timeText.text = result;
            
            text1.Localize(h > 0 ? "hours_reduct" : "minutes_reduct");
            text2.Localize(h > 0 ? "minutes_reduct" : "seconds_reduct");
        }
    }
}