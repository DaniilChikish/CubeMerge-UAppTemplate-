using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UApp.Core.Locits.Scheme;
using UApp.Core.Locits.Signals;
using UApp.Core.Main;
using UApp.Core.Main.Interfaces;
using UniRx;
using UnityEngine;
using Utility.Extensions;
using Object = UnityEngine.Object;

namespace UApp.Core.Locits
{
    public class LockitsManager : BaseAsyncBootable, ILockitsManager
    {
        private readonly IMainConfig _mainConfig;
        private readonly IAssetService _assetService;
        private readonly string PREFS_KEY_LANGUAGE = "CurrentLanguage";

        public string CurrentLanguage
        {
            get
            {
                 return PlayerPrefs.GetString(PREFS_KEY_LANGUAGE, "");
            }
            set
            {
                PlayerPrefs.SetString(PREFS_KEY_LANGUAGE, value);
            }
        }

        public SystemLanguage CurrentSystemLanguage
        {
            get
            {
                try
                {
                    CultureInfo cultureInfo = new CultureInfo(CurrentLanguage);
                    string languageName = cultureInfo.EnglishName;

                    // Видаляємо можливі пробіли в назві мови
                    languageName = languageName.Replace(" ", string.Empty);

                    if (System.Enum.TryParse(languageName, out SystemLanguage systemLanguage))
                    {
                        return systemLanguage;
                    }
                    else
                    {
                        Debug.LogWarning("Мову не знайдено в SystemLanguage: " + languageName);
                        return SystemLanguage.Unknown;
                    }
                }
                catch (CultureNotFoundException)
                {
                    Debug.LogError("Невідомий код мови: " + CurrentLanguage);
                    return SystemLanguage.Unknown;
                }
            }
        }
        public bool ShowKeys => _mainConfig.DebugOptions.ShowLocaleKey;

        private LockitPublicModel _lockitPublicModel;
        public Dictionary<string, string> SupportedLockits { get; private set; }
        private readonly List<Material> _preset = new List<Material>();
        
        public override float LoadingWeight => 270;
        public override float GetLoadingProgress() => 0;

        public LockitsManager(IMainConfig mainConfig, IAssetService assetService) : base()
        {
            _mainConfig = mainConfig;
            _assetService = assetService;
        }

        public override async UniTask InitializeAsync()
        {
            MessageBroker.Default.Receive<ChangeLanguageSignal>().Subscribe(OnChangeLanguage).AddTo(disposables);

            InitSuportedLockits();
            if (string.IsNullOrEmpty(CurrentLanguage))
            {
                CurrentLanguage = _mainConfig.DefaultLang;
                await LoadLanguageAsync();
            }
            else
                await LoadLanguageAsync();
        }

        public Material GetCustomPreset(Material originalPreset)
        {
            if (_preset.Any(m => m.name == originalPreset.name))
                return _preset.First(m => m.name == originalPreset.name);

            var preset = Object.Instantiate(originalPreset);
            preset.name = originalPreset.name;

            _preset.Add(preset);
            return preset;
        }

        private void InitSuportedLockits()
        {
            SupportedLockits = new Dictionary<string, string>();
            foreach (var langKey in _mainConfig.Langs)
            {
                var name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(new CultureInfo(langKey).NativeName);
                SupportedLockits.Add(langKey, name);
            }
        }

        private void OnChangeLanguage(ChangeLanguageSignal args)
        {
            CurrentLanguage = args.LanguageKey;
            LoadLanguageAsync().WrapErrors();
        }

        private async UniTask LoadLanguageAsync()
        {
            try
            {
                _lockitPublicModel = new LockitPublicModel(CurrentLanguage);
                await _lockitPublicModel.ReadAsync(_mainConfig, _assetService);
            }
            catch (Exception e)
            {
                LogError($"Load locale '{CurrentLanguage}' Fail with {e.Message}. Try load 'en'");
                _lockitPublicModel = new LockitPublicModel("en");
                await _lockitPublicModel.ReadAsync(_mainConfig, _assetService);
            }

            _preset.Clear();

            MessageBroker.Default.Publish(new LanguageChangedSignal(CurrentLanguage));
        }

        public string Translate(string localeKey, params string[] p)
        {
            return _lockitPublicModel.Translate(localeKey, p);
        }

        public List<string> FindKeys(string substring){
            return _lockitPublicModel.FindKeys(substring);
        }

        public void MergeDataFromPull(Dictionary<string, LockitPublicScheme> lockits)
        {
            foreach (var data in lockits)
            {
                if (!_mainConfig.Langs.Contains(data.Key))
                    continue;

                var lockit = new LockitPublicModel(data.Key);
                lockit.Update(_mainConfig, data.Value);

                //Если язык совпадает с текущим языком пользователя, то заменяем модель локкита.
                if (CurrentLanguage == data.Key)
                {
                    _lockitPublicModel = lockit;
                }
            }
        }
    }
}