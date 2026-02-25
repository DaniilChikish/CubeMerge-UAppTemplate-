using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Client.UI.Windows.Elements
{
    public class SkinnableComponent : BaseSkinnableComponent
    {
        [SerializeField] private Image _agent;
        [SerializeField] private List<Sprite> _skins;

        public override int SkinCount => _skins.Count;

        protected override void UpdateSkin()
        {
            _agent.sprite = _skins[Skin];
        }
        private void Reset()
        {
            _agent = GetComponent<Image>();
        }
    }
}