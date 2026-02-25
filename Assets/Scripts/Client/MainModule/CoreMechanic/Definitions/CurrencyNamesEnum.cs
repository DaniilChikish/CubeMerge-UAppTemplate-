using System;

namespace UApp.Client.Utility
{
    public static class CurrencyName
    {
        public static string Soft = "coin";
        public static string Hard = "bucks";
        public static string Experience = "xp";
        public static string Energy = "energy";

        internal static bool IsSoftCurrency(this string materialId)
        {
            return materialId == Soft;
        }
        internal static bool IsHardCurrency(this string materialId)
        {
            return materialId == Hard;
        }

        internal static bool IsExperience(this string materialId)
        {
            return materialId == Experience;
        }
    }
}
