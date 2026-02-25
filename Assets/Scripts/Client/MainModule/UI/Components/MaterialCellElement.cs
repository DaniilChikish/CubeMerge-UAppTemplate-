using UApp.Client.DataModels.Private;
using UApp.Client.DataModels.Public.Scheme;
using UApp.Client.Providers;
using UApp.Client.Signals;
using UApp.Client.UI.HUD.HintClouds.Params;
using UApp.Client.Utility;
using UApp.Core.DataModels.Interfaces;
using UApp.Core.Services.Assets;
using UniRx;
using UnityEngine;
using Zenject;

namespace UApp.Client.UI.Windows.Elements
{
    public class MaterialCellElement : BaseItemCellElement
    {
        [SerializeField] private Transform pointForHint;

        [Inject] protected ICurrencyProvider currencyProvider;
        [Inject] protected IRuntimeModelProvider privateModelProvider;

        public override void ProvideData(object data)
        {
            var (materialID, count, spriteProvider) = ((string, string, ISpriteAtlasProvider))data;

            this.materialID = materialID;

            if (_image != null)
            {
                if (currencyProvider.IsCurrency(materialID))
                {
                    _image.sprite = spriteProvider.GetItemIcon(materialID);
                }
            }

            if (_titleTxt != null)
            {
                if (currencyProvider.IsCurrency(materialID))
                {
                    CurrencyPublicItem plantScheme = currencyProvider.GetCurrencySheme(materialID);
                    _titleTxt.Localize(plantScheme.Title);
                }
            }

            if (_countTxt != null)
            {
                _countTxt.text = count;
            }
        }

        /// <summary>
        /// Игрок нажал на коллайдер
        /// </summary>
        protected override void OnClick()
        {
            if (!currencyProvider.IsCurrency(materialID)) return;

            if (materialID == CurrencyName.Hard || materialID == CurrencyName.Soft) return;

            var scheme = currencyProvider.GetCurrencySheme(materialID);

            IHintParam param = new DescriptionCurrencyHintParam
            {
                SpawnPosition = pointForHint.position,
                TitleText = scheme.Title,
                DescriptionText = scheme.Description,
                CountOnStock = privateModelProvider.Get<IStockModel>().Count(materialID),
                Id = scheme.ID
            };

            MessageBroker.Default.Publish(new HintCloudSignal("", param, transform.GetInstanceID(), this.transform as RectTransform));
        }

        protected override void OnLongPress()
        {
        }
    }
}