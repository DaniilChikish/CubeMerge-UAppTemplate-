using System;
using UnityEngine;

namespace UApp.Core.Locits
{
    /// <summary>
    /// Преобразование секунд в удобочитаемые форматы
    /// </summary>
    public class TimeConvertUtil
    {
        private readonly ILockitsManager _lockitsManager;

        private const string YearsWithDaysKeyMultiple = "years_days_multiple";
        private const string YearsWithDaysKeySingle = "years_days";
        private const string YearsKeyMultiple = "years_multiple";
        private const string YearsKeySingle = "years";
        private const string DaysWithHoursKey = "days_hours";
        private const string DaysKey = "days";
        private const string HoursWithMinutesKey = "hours_minutes";
        private const string HoursKey = "hours";
        private const string MinutesWithSecondsKey = "minutes_seconds";
        private const string MinutesKey = "minutes";
        private const string SecondsKey = "seconds";

        public TimeConvertUtil(ILockitsManager lockitsManager)
        {
            _lockitsManager = lockitsManager;
        }

        /// <summary>
        /// Переводит секунды в текст времени формата 08:03:02 или 03:02
        /// </summary>
        public string SecondsToString(int time)
        {
            var ts = TimeSpan.FromSeconds(time);

            var h = ts.Hours + ts.Days * 24;
            var result = string.Empty;
            if (h > 0)
                result = $"{h:00}:";

            return result + $"{ts.Minutes:00}:{ts.Seconds:00}";
        }

        /// <summary>
        /// Переводит секунды в удобочитаемый формат вида 2ч 38м
        /// </summary>
        /// <param name="time">время в секундах</param>
        /// <param name="displayZero">отображать во времени 0с или нет. Нужно отображать в тикающих таймерах</param>
        /// <param name="forceHours">если нужно игнорировать дни и выводить дату в часах</param>
        /// <param name="schowSeconds">если true, то выведется mm:ss, в противном случае только mm</param>
        /// <returns></returns>
        public string SecondsToStringLocalized(int time, bool displayZero = false, bool forceHours = false, bool schowSeconds = true)
        {
            var ts = TimeSpan.FromSeconds(time);
            if (ts.Days >= 365)
            {
                var y = ts.Days / 365;
                var d = ts.Days - y * 365;

                // Если до четырёх лет включительно, то пишем не лет, а год
                if (y <= 4)
                {
                    if(d > 0)
                        return _lockitsManager.Translate(YearsWithDaysKeySingle, y.ToString(), d.ToString());
                    
                    return _lockitsManager.Translate(YearsKeySingle, y.ToString());
                }

                // Если 5+ лет, то пишет не годов, а лет
                if (d > 0)
                    return _lockitsManager.Translate(YearsWithDaysKeyMultiple, y.ToString(), d.ToString());

                return _lockitsManager.Translate(YearsKeyMultiple, y.ToString());
            }
            
            if (ts.Days >= 1)
            {
                var d = ts.Days;
                var h = ts.Hours;

                if (forceHours)
                    return _lockitsManager.Translate(HoursKey, (ts.Days * 24).ToString());

                
                if(h > 0)
                    return _lockitsManager.Translate(DaysWithHoursKey, d.ToString(), h.ToString());
                
                return _lockitsManager.Translate(DaysKey, d.ToString());
            }

            if (ts.Hours >= 1)
            {
                var h = ts.Hours;
                var min = ts.Minutes + (ts.Seconds > 0 ? 1 : 0);
                if (min >= 60)
                {
                    min = 0;
                    h++;
                }

                if (min > 0)
                    return _lockitsManager.Translate(HoursWithMinutesKey, h.ToString(), min.ToString());

                return _lockitsManager.Translate(HoursKey, h.ToString());
            }

            if (ts.Minutes >= 1)
            {
                if (schowSeconds && (ts.Seconds > 0 || displayZero))
                    return _lockitsManager.Translate(MinutesWithSecondsKey, ts.Minutes.ToString(),
                        ts.Seconds.ToString());

                return _lockitsManager.Translate(MinutesKey, ts.Minutes.ToString());
            }

            return _lockitsManager.Translate(SecondsKey, ts.Seconds.ToString());
        }
    }
}