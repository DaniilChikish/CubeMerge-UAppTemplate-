using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UApp.Editor
{

    public class ColorComponentCalculator : EditorWindow
    {
        public string colorHex1 = "";
        public string colorHex2 = "";
        public string colorHex3 = "";

        public string grayHex = "";

        [MenuItem("UApp/ColorComponentCalculator")]
        private static void ShowWindow()
        {
            var window = GetWindow<ColorComponentCalculator>();
            window.titleContent = new GUIContent("Calculator");
            window.Show();

        }

        private void OnGUI()
        {
            colorHex1 = EditorGUILayout.TextField("Base Color", colorHex1);
            if (colorHex1.Length > 0 && colorHex1[0]!='#')
            {
                colorHex1 = "#" + colorHex1;
            }

            colorHex2 = EditorGUILayout.TextField("Color 2", colorHex2);
            if (colorHex2.Length > 0 && colorHex2[0]!='#')
            {
                colorHex2 = "#" + colorHex2;
            }

            colorHex3 = EditorGUILayout.TextField("Color 3", colorHex3);
            if (colorHex3.Length>0 && colorHex3[0] != '#')
            {
                colorHex3 = "#" + colorHex3;
            }

            if (GUILayout.Button("Calculate"))
                Calculate();

            grayHex = EditorGUILayout.TextField("Gray", grayHex);
            if (grayHex.Length > 0 && grayHex[0] != '#')
            {
                grayHex = "#" + grayHex;
            }
            if (GUILayout.Button("Get gray"))
                GetGray();
        }
        private void Calculate()
        {
            Debug.Log("####");
            var baseColor = HexToColor(colorHex1);
            Debug.Log($"Input: {baseColor}");
            Debug.Log($"Tint: '{ColorUtility.ToHtmlStringRGBA(baseColor)}'");
            Debug.Log($"Base: '{ColorUtility.ToHtmlStringRGBA(Color.white)}'");
            if (!string.IsNullOrEmpty(colorHex2))
            {
                var originColor = HexToColor(colorHex2);
                var color = new Color(Mathf.Clamp01(originColor.r / baseColor.r), Mathf.Clamp01(originColor.g / baseColor.g), Mathf.Clamp01(originColor.b / baseColor.b));
                var av = (color.r + color.g + color.b) / 3f;
                Debug.Log($"Color 2: '{ColorUtility.ToHtmlStringRGBA(new Color(av, av, av))}'");
            }
            if (!string.IsNullOrEmpty(colorHex3))
            {
                var originColor = HexToColor(colorHex3);
                var color = new Color(Mathf.Clamp01(originColor.r / baseColor.r), Mathf.Clamp01(originColor.g / baseColor.g), Mathf.Clamp01(originColor.b / baseColor.b));
                var av = (color.r + color.g + color.b) / 3f;
                Debug.Log($"Color 3: '{ColorUtility.ToHtmlStringRGBA(new Color(av, av, av))}'");
            }
            Debug.Log("####");
        }

        private void GetGray()
        {
            Debug.Log("####");
            var baseColor = HexToColor(grayHex);
            Debug.Log($"Input: {baseColor}");
            var av = (baseColor.r + baseColor.g + baseColor.b) / 3f;
            Debug.Log($"Gray: '{ColorUtility.ToHtmlStringRGBA(new Color(av, av, av))}'");
            Debug.Log("####");
        }
        Color HexToColor(string hex)
        {
            // Вилучення значень каналів (R, G, B) з hex-коду
            Color color = Color.black;
            ColorUtility.TryParseHtmlString(hex, out color);
            return color;
        }
    }
}