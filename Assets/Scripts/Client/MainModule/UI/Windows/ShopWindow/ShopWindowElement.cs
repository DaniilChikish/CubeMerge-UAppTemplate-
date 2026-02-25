using UApp.Core.UI.Windows.CommonElements;
using UApp.Client.DataModels.Public.Schemes;
using UApp.Client.Models.Public.Schemes;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Client.UI.Windows
{
    public class ShopWindowElement : MonoBehaviour
    {
        public RewardTemplateItem Reward { get; private set; }
        public ShopOffer Offer { get; private set; }

        [SerializeField] private GameObject _mention;
        [SerializeField] private GameObject _bonus;
        [SerializeField] private TMP_Text _timer_label;
        [SerializeField] private TMP_Text _bonus_label;
        [SerializeField] private TMP_Text _name_label;
        [SerializeField] private TMP_Text _desc_label;
        [SerializeField] private Image[] _icon_sources;
        [SerializeField] private TMP_Text _value_old_label;
        [SerializeField] private TMP_Text _value_new_label;
        [SerializeField] private TMP_Text _real_money_name_label;
        [SerializeField] private Image[] _colorable_images;
        [SerializeField] private Image[] _resource_icon_sources;
        [SerializeField] private ButtonWithImageText _purchase_button;
        private DateTime _activeTargetTime;
        private int _bonusValue;

        public void SetPurchaseInfo(RewardTemplateItem reward, ShopOffer offer)
        {
            Reward = reward;
            Offer = offer;
        }

        public void SetMentionState(bool state)
        {
            if (_mention)
            {
                _mention.SetActive(state);
            }
        }

        public void SetBonus(int value)
        {
            _bonusValue = value;

            if (_bonus)
            {
                _bonus.SetActive(value > 100);
            }

            if (_bonus_label)
            {
                _bonus_label.text = $"<color=#FFFF79><size=23>{value}%</size></color> value";
            }
        }

        public void SetMainIcon(Sprite icon)
        {
            foreach (var img in _icon_sources)
            {
                img.sprite = icon;
            }
        }

        public void SetResourceIcon(Sprite icon)
        {
            foreach (var img in _resource_icon_sources)
            {
                img.sprite = icon;
            }
        }

        public void SetValue(int value, bool includeBonus)
        {
            var actualValue = (int)(value * _bonusValue / 100f);

            if (_value_new_label)
            {
                _value_new_label.text = includeBonus ? actualValue.ToString() : value.ToString();
            }

            if(_value_old_label)
            {
                _value_old_label.text = value.ToString();
                _value_old_label.gameObject.SetActive(_bonusValue > 100 && includeBonus);
            }
        }

        public void SetColor(Color color)
        {
            foreach (var img in _colorable_images)
            {
                img.color = color;
            }
        }

        public void SetTimer(DateTime targetTime)
        {
            _activeTargetTime = targetTime;
        }

        public void SetName(string text)
        {
            if (_name_label)
            {
                _name_label.text = text;
            }
        }

        public void SetDescription(string text)
        {
            if (_desc_label)
            {
                _desc_label.text = text;
            }
        }

        public void SetPurchaseInfo(Sprite currencyIcon, int currencyCount, Action<ShopWindowElement> onClick)
        {
            if(_purchase_button)
            {
                _purchase_button.SetIcon(currencyIcon);
                _purchase_button.SetText(currencyCount.ToString());
                _purchase_button.SetAction(() => onClick(this));
            }
        }

        public void SetPurchaseInfo(string currencyName, int currencyCount, Action<ShopWindowElement> onClick)
        {
            if (_purchase_button)
            {
                if(_real_money_name_label)
                {
                    _real_money_name_label.text = currencyName;
                }

                _purchase_button.SetText(currencyCount.ToString());
                _purchase_button.SetAction(() => onClick(this));
            }
        }

        private void UpdateTimer()
        {

        }
    }
}
