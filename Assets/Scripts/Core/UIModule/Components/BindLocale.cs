using TMPro;
using UApp.Core.Locits;
using UApp.Core.Locits.Signals;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Core.UI.Components
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    [DisallowMultipleComponent]
    public class BindLocale : MonoBehaviour
    {
        [SerializeField] private string localeKey;

        private ILockitsManager _lockitsManager;

        // Так как вызвать локализацию текста можно кодом, а можно даждаться исполнения Start(), появляется конфликт.
        // Start переписывает результат исполнения из кода. Потому если поле локализовано из кода, на старте - не будет.
        private bool _isLocalizedFromCode = false;
        private TextMeshProUGUI _tmp;

        public string Key => localeKey;
        public TextMeshProUGUI TextMesh
        {
            get
            {
                if (_tmp == null)
                    _tmp = GetComponent<TextMeshProUGUI>();
                return _tmp;
            }
        }
        [Inject] 
        private void Inject(ILockitsManager lockitsManager)
        {
            _lockitsManager = lockitsManager;
            MessageBroker.Default.Receive<LanguageChangedSignal>().Subscribe(SetText).AddTo(this);
        }
		private void Start()
        {
            if (_lockitsManager != null && !_isLocalizedFromCode)
            {
                SetText(null);
            }
        }

        /// <summary>
        /// Локализировать текстовку
        /// </summary>
        /// <param name="key">ключ локали</param>
        /// <param name="p">параметры которые вставит в локализированый текст</param>
        public void Localize(string key, params string[] p)
        {
            localeKey = key;
            SetParams(p);
        }

        /// <summary>
        /// Установить параметры которые вставит в локализированый текст
        /// </summary>
        /// <param name="p">параметры</param>
        public void SetParams(params string[] p)
        {
            if (_lockitsManager != null)
                SetParametrizedText(p);
        }
        
        private void SetText(LanguageChangedSignal signal)
        {
            if (!string.IsNullOrEmpty(localeKey))
                SetParametrizedText();
        }
        
        private void SetParametrizedText(params string[] p)
        {
            if (string.IsNullOrEmpty(localeKey))
            {
                TextMesh.SetText(string.Empty);
                return;
            }
            if (_lockitsManager.ShowKeys)
            {
                TextMesh.SetText(localeKey);
                return;
            }

            string originalText;

            originalText = _lockitsManager.Translate(localeKey, p);

            _isLocalizedFromCode = true;
            TextMesh.SetText(originalText);
        }

        public void ChangeFontMaterial(Material preset)
        {
            TextMesh.fontSharedMaterial = preset;
        }
    }
}