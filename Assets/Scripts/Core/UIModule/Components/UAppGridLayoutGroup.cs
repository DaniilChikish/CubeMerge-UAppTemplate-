using UnityEngine;
using UnityEngine.UI;

namespace UApp.Core.UI.Components
{
    public class UAppGridLayoutGroup : GridLayoutGroup
    {
        [SerializeField] protected int _cellsPerLine = 1;
        [SerializeField] protected float _aspectRatio = 1;

        public override void SetLayoutVertical()
        {
            float width = GetComponent<RectTransform>().rect.width;
            float useableWidth = width - padding.horizontal - (_cellsPerLine - 1) * spacing.x;
            float cellWidth = useableWidth / _cellsPerLine;

            cellSize = new Vector2(cellWidth, cellWidth * _aspectRatio);

            base.SetLayoutVertical();
        }
    }
}
