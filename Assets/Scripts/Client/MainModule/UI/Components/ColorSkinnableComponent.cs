using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UApp.Client.UI.Windows.Elements
{
    public class ColorSkinnableComponent : BaseSkinnableComponent
    {
        [SerializeField] private List<Graphic> _agents;
        [SerializeField] private List<Color> _colors;
        public override int SkinCount => _colors.Count;

        protected override void UpdateSkin()
        {
            foreach (var agent in _agents)
            {
                agent.color = _colors[Skin];
            }
        }

        public void SetColorList(List<Color> colorList)
        {
            _colors = colorList;
        }
    }
}
