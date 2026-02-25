using System;
using System.Collections.Generic;
using UApp.Client.DataModels.Public;
using UApp.Client.DataModels.Public.Schemes;
using UApp.Client.Managers;
using UApp.Client.Models.Public;
using UApp.Client.Providers;
using UApp.Core.Locits;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using UApp.Core.Services.Assets;
using UApp.Core.UI.Windows.Controllers;
using UnityEngine;
using Utility;
using Zenject;

namespace UApp.Client.UI.Windows
{
    public class ShopWindowController : BaseWindowController
    {
        public static string Prefab => "ShopWindow";

        [SerializeField] private SerializableDictionary<ShopCategory, ButtonWithSkinComponent> _menu;
        [SerializeField] private SerializableDictionary<ShopCategory, GameObject> _contents;
        [SerializeField] private SerializableDictionary<ShopCategory, Transform> _containers;
        [SerializeField] private SerializableDictionary<ShopCategory, ShopWindowElement> _prefabs;

        [Inject] private RewardTemplatePublicModel _rewardModel;
        [Inject] private ShopPublicModel _shopModel;
        [Inject] private ITimeManager _timeManager;
        [Inject] private ILockitsManager _lockitsManager;
        [Inject] private ISpriteAtlasProvider _spriteAtlasProvider;
        [Inject] private IRewardTemplateProvider _rewardTemplateProvider;
        [Inject] private IStockManager _stockManager;
       
        private ShopCategory _activeCategory;
        private Dictionary<ShopCategory, List<ShopWindowElement>> _cache;

        public override void Initialize()
        {
            base.Initialize();

            _activeCategory = ShopCategory.Deals;
            _cache = new()
            {
                { ShopCategory.Deals,   new() },
                { ShopCategory.Gold,    new() },
                { ShopCategory.Cards,   new() },
                { ShopCategory.Chests,  new() },
                { ShopCategory.Bundles, new() },
            };

            LoadActiveCategory();
        }

        protected override void BeforeOpenHook()
        {
            base.BeforeOpenHook();
            InitializeMenuButtons();
            UpdateContentsState();
        }

        private void InitializeMenuButtons()
        {
            UpdateMenuButtonsSkin();

            foreach (var button in _menu)
            {
                button.Value.onClick.RemoveAllListeners();
                button.Value.onClick.AddListener(() => OnMenuButtonClick(button.Key));
            }
        }
        private void OnMenuButtonClick(ShopCategory category)
        {
            _activeCategory = category;
            UpdateMenuButtonsSkin();
            UpdateContentsState();
            ClearActiveCategoryCache();
            LoadActiveCategory();
        }

        private void UpdateMenuButtonsSkin()
        {
            foreach (var button in _menu)
            {
                button.Value.Skin.SetSkin(_activeCategory == button.Key ? 1 : 0);
            }
        }

        private void UpdateContentsState()
        {
            foreach (var content in _contents)
            {
                content.Value.SetActive(content.Key == _activeCategory);
            }
        }

        private void ClearActiveCategoryCache()
        {
            var cache = _cache[_activeCategory];

            foreach (var item in cache)
            {
                Destroy(item.gameObject);
            }

            cache.Clear();
        }

        private void LoadActiveCategory()
        {
            if(_shopModel.TryGetOffersByCategory(_activeCategory, out var list))
            {
                foreach (var offer in list)
                {
                    var template = _rewardModel.Find(offer.RewardKey);
                    var prefab = _prefabs[_activeCategory];
                    var container = _containers[_activeCategory];
                    var element = Instantiate(prefab, container);

                    if(offer.PriceType == ShopCategoryCurrency.Soft)
                    {
                        var resourceIcon = _spriteAtlasProvider.GetSprite("coin", SpriteAtlasTag.items.ToString());
                        element.SetPurchaseInfo(resourceIcon, Convert.ToInt32(offer.PriceValue), OnElementPurchaseClick);
                    }
                    else if(offer.PriceType == ShopCategoryCurrency.Hard)
                    {
                        var resourceIcon = _spriteAtlasProvider.GetSprite("bucks", SpriteAtlasTag.items.ToString());
                        element.SetPurchaseInfo(resourceIcon, Convert.ToInt32(offer.PriceValue), OnElementPurchaseClick);
                    }
                    else if (offer.PriceType == ShopCategoryCurrency.Real)
                    {
                        element.SetPurchaseInfo("USD", 0, OnElementPurchaseClick); //TODO: Apply local currency name and price
                    }
                    else
                    {
                        element.SetPurchaseInfo("", Convert.ToInt32(offer.PriceValue), OnElementPurchaseClick);
                    }

                    switch (_activeCategory)
                    {
                        case ShopCategory.Deals:
                            break;
                        case ShopCategory.Gold:
                            element.SetResourceIcon(_spriteAtlasProvider.GetSprite("coin", SpriteAtlasTag.items.ToString()));
                            break;
                        case ShopCategory.Cards:
                            element.SetResourceIcon(_spriteAtlasProvider.GetSprite("bucks", SpriteAtlasTag.items.ToString()));
                            break;
                        case ShopCategory.Chests:
                            break;
                        case ShopCategory.Bundles:
                            break;
                        case ShopCategory.Free:
                            break;
                    }
                   
                    element.SetMainIcon(_spriteAtlasProvider.GetSprite(offer.MainImage, SpriteAtlasTag.ui_icons.ToString()));
                    element.SetPurchaseInfo(template, offer);
                    element.SetName(offer.Name);
                    element.SetDescription(offer.Description);
                    element.SetBonus(offer.CountPercent);
                    element.SetValue(template.MainItems[0].Materials[0].Min, true);
                    element.gameObject.SetActive(true);
                    _cache[_activeCategory].Add(element);
                }
            }
        }


        private void OnElementPurchaseClick(ShopWindowElement element)
        {
            var playerSpend = new Dictionary<string, int>();
            var @params = new GameeventParamsContainer();

            switch (element.Offer.PriceType)
            {
                case ShopCategoryCurrency.Soft:

                    break;
                case ShopCategoryCurrency.Hard:

                    break;
                case ShopCategoryCurrency.Real:

                    break;
            }

            _rewardTemplateProvider.GiveReward(element.Reward.Id, element.Offer.CountPercent / 100f, "shop");
        }
    }
}  
