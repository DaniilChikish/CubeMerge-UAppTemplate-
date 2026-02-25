using System;
using TMPro;
using UApp.Client.CoreMechanic;
using UApp.Client.DataModels.Private;
using UApp.Client.Providers;
using UApp.Client.Signals;
using UApp.Client.UI.Components;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Services.Assets;
using UApp.Core.UI.Components;
using UApp.Core.UI.Interfaces;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utility.Extensions;
using Zenject;

namespace UApp.Client.UI.Windows.Elements
{
    /// <summary>
    /// Поведение для базового элемента материала. Умеет настраивать спрайт в соответствии с materialId.
    /// Также имеет методы SetupCount меняющихх подпись элемента.
    /// SetCountTextPreset позволяет менять шрифт в зависимости от ид материала
    /// </summary>
    public class MaterialItemBehaviour : MonoBehaviour, IUITutorialTarget
    {
        [SerializeField] protected Image materialIcon;
        [SerializeField] protected BindLocale materialTitle;
        [SerializeField] protected TextMeshProUGUI countText;
        [SerializeField] protected GameObject checkmark;

        [Tooltip("Для разных материалов можно указать разный шрифт")]
        [SerializeField] protected ColorPreset[] colorPresets;

        [SerializeField] private Button _clickCollider;
        [SerializeField] private Transform _pointForHint;

        [Header("Settings")]
        [Tooltip("Extra Override Format for material text")]
        [SerializeField] private string _formatSetupCounterText;

        [SerializeField] private bool _isFlippedX;

        protected ISpriteAtlasProvider _spriteAtlasManager;
        private IRuntimeModelProvider _privateModelProvider;
        private IPublicModelProvider _publicModelProvider;
        protected IItemProvider itemProvider;
        private ICurrencyProvider currencyProvider;
        private int _countNeed;
        private IDisposable _subscription;
        private bool _showCheckmark = true;

        public int MaterialCount { get; protected set; }

        public string MaterialId { get; protected set; }
        public string Key => gameObject.name;
        public RectTransform Rect => this.transform as RectTransform;
        public Vector2 PositionOffset => Vector2.zero;
        public Vector2 SizeOffset => Vector2.zero;
        public bool IsSquare => true;
        public bool UpdatePosition => true;
        public virtual Action OnClick => null;
        public Action OnSelect => null;
        public Action OnTouchDown => null;

        [Inject]
        private void Inject(
            ISpriteAtlasProvider spriteAtlasManager,
            IRuntimeModelProvider privateModelProvider,
            IPublicModelProvider publicModelProvider,
            IItemProvider itemProvider,
            ICurrencyProvider currencyProvider)
        {
            _spriteAtlasManager = spriteAtlasManager;
            _privateModelProvider = privateModelProvider;
            _publicModelProvider = publicModelProvider;
            this.itemProvider = itemProvider;
            this.currencyProvider = currencyProvider;
        }

        public void Start()
        {
            if (_clickCollider != null)
                _clickCollider.onClick.AddListener(OnClickCollider);
        }

        /// <summary>
        /// Игрок нажал на коллайдер
        /// </summary>
        private void OnClickCollider()
        {

        }

        public void SetMaterialAlpha(float alpha)
        {
            if (materialIcon == null)
                return;

            Color color = materialIcon.color;
            color.a = alpha;

            materialIcon.color = color;
        }

        public void SetColorTxtAlpha(float alpha)
        {
            Color color = countText.color;
            color.a = alpha;

            countText.color = color;
        }

        /// <summary>
        /// Меняет спрайт элемента в соответствии с materialId.
        /// </summary>
        /// <param name="materialId"></param>
        protected virtual void SetupMaterial(UnifiedStockableItemView itemView)
        {
            if (materialTitle != null)
                materialTitle.Localize(itemProvider.GetTitle(itemView.Name));
            SetupGeneralEntity(itemView.Name, EntryType.Currency);
        }

        /// <summary>
        /// Меняет спрайт элемента в соответствии с unitId.
        /// </summary>
        /// <param name="unitId"></param>
        protected virtual void SetupUnit(UnifiedStockableItemView itemView)
        {
            if (materialTitle != null)
                materialTitle.Localize(itemView.Name);
            SetupGeneralEntity(itemView.Name, EntryType.Unit);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        protected virtual void SetupVirtual(UnifiedStockableItemView itemView)
        {
            SetupGeneralEntity(itemView.Name, EntryType.None);
        }
        public void SetupUnknownEntity(string entity)
        {
            if (currencyProvider.IsCurrency(entity))
            {
                SetupMaterial(UnifiedStockableItemView.CurrencyItemView(entity, 1));
            }
            else
            {
                SetupVirtual(new UnifiedStockableItemView()
                {
                    Name = entity,
                    Type = EntryType.None
                });
            }
        }
        /// <summary>
        /// Меняет спрайт элемента в соответствии с materialId.
        /// </summary>
        /// <param name="unitId"></param>
        public void SetupEntity(UnifiedStockableItemView itemView)
        {
            switch (itemView.Type)
            {
                case EntryType.Currency:
                    {
                        SetupMaterial(itemView);
                        break;
                    }
                case EntryType.Unit:
                    {
                            SetupUnit(itemView);
                        break;
                    }
                default:
                    {
                        SetupVirtual(itemView);
                        break;
                    }
            }
        }
        private void SetupGeneralEntity(string entity, EntryType type)
        {
            MaterialId = entity;
            if (materialIcon != null)
                materialIcon.sprite = GetSprite(entity, type);
            SetCountTextPreset(entity);
        }

        private Sprite GetSprite(string entity, EntryType type)
        {
            switch (type)
            {
                case EntryType.Currency:
                    {
                       return _spriteAtlasManager.GetItemIcon(entity);
                    }
                case EntryType.Unit:
                    {
                        return _spriteAtlasManager.GetUnitIcon(entity);
                    }
                default:
                    {
                        return _spriteAtlasManager.GetSprite(entity, "ui_icons");
                    }
            }
        }

        /// <summary>
        /// Меняет подпись элемента, указывая в ней полученно количество.
        /// </summary>
        /// <param name="count"></param>
        public virtual void SetupCount(int count)
        {
            MaterialCount = count;
            string text = count.ConvertToCashForm();

            if (!_formatSetupCounterText.IsNullOrEmpty())
                text = string.Format(_formatSetupCounterText, text);
            countText.gameObject.SetActive(count > 0);
            countText.text = text;
        }

        protected virtual string CountsToString(int countNeed, int countAvailable)
        {
            var color = countAvailable < countNeed ? "#B93221" : "#51AC1A";

            return $"<color={color}>{countAvailable.ConvertToCashForm()}</color>/{countNeed.ConvertToCashForm()}";
        }

        /// <summary>
        /// Меняет подпись элемента, указывая в ней имееющееся количество и через '/' требуемое количество.
        /// Если не хватает материалов - меняет цвет доступных материалов на красный, иначе на зеленый.
        /// </summary>
        /// <param name="countNeed"></param>
        /// <param name="countAvailable"></param>
        private void SetupCount(int countNeed, int countAvailable)
        {
            _countNeed = countNeed;
            MaterialCount = countNeed;

            if (countText)
                countText.text = CountsToString(countNeed, countAvailable);

            if (checkmark != null && _showCheckmark)
                checkmark.SetActive(countAvailable >= countNeed);
        }

        /// <summary>
        /// Меняет подпись элемента, указывая в ней полученно количество и через / требуемое количество.
        /// Если не хватает материалов - меняет цвет доступных материалов на красный, иначе на зеленый.
        /// Показывает или скрывает галочку в зависимости от ее наличия, количества материалов и showCheckmark.
        /// Подписывается на изменение склада.
        /// </summary>
        /// <param name="countNeed"></param>
        /// <param name="countAvailable"></param>
        /// <param name="showCheckmark"></param>
        public virtual void SetupCount(int countNeed, int countAvailable, bool showCheckmark = true)
        {
            _showCheckmark = showCheckmark;

            SetupCount(countNeed, countAvailable);

            if (_subscription == null)
            {
                _subscription = MessageBroker.Default.Receive<StockChangedSignal>().Subscribe(OnStockChanged).AddTo(this);
            }
        }

        private void OnStockChanged(StockChangedSignal signal)
        {
            if (string.IsNullOrEmpty(MaterialId) || string.IsNullOrEmpty(signal.Id) || MaterialId != signal.Id)
                return;

            var count = _privateModelProvider.Get<IStockModel>().Count(MaterialId);
            SetupCount(_countNeed, count);
        }

        /// <summary>
        /// Возвращает мировую позицию иконки материала.
        /// </summary>
        /// <returns></returns>
        public Vector3 MaterialIconWorldPosition()
        {
            return materialIcon.transform.position;
        }
        public virtual void Highlight(bool enable) { }

        protected virtual void SetCountTextPreset(string materialId)
        {
            if (colorPresets == null || colorPresets.Length == 0)
                return;

            foreach (var preset in colorPresets)
            {
                if (preset.Key == materialId)
                {
                    countText.fontSharedMaterial = preset.Preset;
                    countText.color = preset.Color;
                    return;
                }
            }
            //берем первый по умолчанию
            countText.fontSharedMaterial = colorPresets[0].Preset;
            countText.color = colorPresets[0].Color;
        }

        public void SetInteractable(bool enable)
        {
            if (_clickCollider != null)
                _clickCollider.interactable = enable;
        }

        [Serializable]
        public class ColorPreset
        {
            public string Key;
            public Material Preset;
            public Color Color;
        }
    }
}
