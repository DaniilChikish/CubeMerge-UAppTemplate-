using UnityEditor;
using UnityEngine;

/// <summary>
/// Скрипт для выставления Pivot для всех выделенных спрайтов
/// </summary>
public class SpriteSetCustomPivot : EditorWindow
{
    private Vector2 _pivot;

    [MenuItem("UApp/SpriteSetCustomPivot")]
    private static void ShowWindow()
    {
        var window = GetWindow<SpriteSetCustomPivot>();
        window.titleContent = new GUIContent("Set pivot");
        window.Show();
    }

    private void OnGUI()
    {
        _pivot = EditorGUILayout.Vector2Field("Pivot", _pivot);
        if (GUILayout.Button("Set"))
            SetPivotForSelected();
    }

    private void SetPivotForSelected()
    {
        foreach (var o in Selection.objects)
        {
            if (!(o is Texture2D)) continue;
            var path = AssetDatabase.GetAssetPath(o);
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.spritePivot = _pivot;
            var texSettings = new TextureImporterSettings();
            ti.ReadTextureSettings(texSettings);
            texSettings.spriteAlignment = (int)SpriteAlignment.Custom;
            ti.SetTextureSettings(texSettings);
            ti.SaveAndReimport();
        }
    }
}
