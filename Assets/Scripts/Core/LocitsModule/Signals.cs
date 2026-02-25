namespace UApp.Core.Locits.Signals
{
    public class ChangeLanguageSignal
    {
        public string LanguageKey;

        public ChangeLanguageSignal(string languageKey)
        {
            LanguageKey = languageKey;
        }
    }

    public class LanguageChangedSignal
    {
        public string LanguageKey;

        public LanguageChangedSignal(string languageKey)
        {
            LanguageKey = languageKey;
        }
    }
}
