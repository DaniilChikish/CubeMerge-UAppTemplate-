using NaughtyAttributes;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Client.UI.Windows.Elements
{
    [Serializable]
    public class ImageTextSkin
    {
        public Sprite ImageSkin;
        public Color TextColorSkin;
    }

    public class ImageTextSkinnableComponent : BaseSkinnableComponent
    {
        [SerializeField] private Image _agentImage;
        [SerializeField] private TMP_Text _agentText;
        [SerializeField] private List<ImageTextSkin> _skins;

        public TMP_Text Text => _agentText;

        public override int SkinCount => _skins.Count;

        protected override void UpdateSkin()
        {
            _agentImage.sprite = _skins[Skin].ImageSkin;
            _agentText.color = _skins[Skin].TextColorSkin;
        }

        [Button("Fill")]
        private void FillValus()
        {
            _agentImage = GetComponentInChildren<Image>();
            _agentText = GetComponentInChildren<TMP_Text>();
        }
    }
}