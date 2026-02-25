using System;
using TMPro;
using UnityEngine;
namespace UApp.Core.UI
{
    /// <summary>
    /// Расширение, позволяющее взаимодействовать с UI Text Mesh Pro
    /// </summary>
    public static class TextMeshProExtensions
    {
        // Замена шрифта и материала UI текст меша
        // ВАЖНО!!!
        // Если текст локализируется с использованием BindLocale то использование метода нежелательно
        public static void SetTextMaterial(this TextMeshProUGUI text, TextFontSet fontSet)
        {
            text.font = fontSet.fontAsset;
            text.fontMaterial = fontSet.material;
        }
    }

    /// <summary>
    /// Сериализируемый класс, для задавания пресетов шрифта из эдитора 
    /// </summary>
    [Serializable]
    public class TextFontSet
    {
        public TMP_FontAsset fontAsset;
        public Material material;
    }
}
