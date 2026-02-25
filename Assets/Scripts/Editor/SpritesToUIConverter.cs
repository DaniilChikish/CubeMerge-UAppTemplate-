using NaughtyAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Utility
{
    public class SpritesToUIConverter : MonoBehaviour
    {
        [Button]
        private void Convert()
        {
            foreach (var child in this.transform.GetComponentsInChildren<SpriteRenderer>().OrderBy(x=>x.sortingOrder))
            {
                var image = child.gameObject.AddComponent<Image>();
                image.sprite = child.sprite;
                image.SetNativeSize();
                image.transform.localPosition = child.transform.localPosition * 100;
                image.transform.SetAsLastSibling();
                DestroyImmediate(child);
            }
        }
    }
}
