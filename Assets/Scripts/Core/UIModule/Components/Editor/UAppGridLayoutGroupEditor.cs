using UnityEditor;
using UnityEngine;

namespace UApp.Core.UI.Components
{
    [CustomEditor(typeof(UAppGridLayoutGroup))]
    public class UAppGridLayoutGroupEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            UAppGridLayoutGroup group = (this.target as UAppGridLayoutGroup);
            group.padding = new RectOffset(EditorGUILayout.IntField("P Left", group.padding.left), group.padding.right, group.padding.top, group.padding.bottom);
            group.padding = new RectOffset(group.padding.left, EditorGUILayout.IntField("P Right", group.padding.right), group.padding.top, group.padding.bottom);
            group.padding = new RectOffset(group.padding.left, group.padding.right, EditorGUILayout.IntField("P Top", group.padding.top), group.padding.bottom);
            group.padding = new RectOffset(group.padding.left, group.padding.right, group.padding.top, EditorGUILayout.IntField("P Bottom", group.padding.bottom));
            EditorGUILayout.PropertyField(this.serializedObject.FindProperty("m_Spacing"));
            EditorGUILayout.PropertyField(this.serializedObject.FindProperty("m_StartCorner"));
            EditorGUILayout.PropertyField(this.serializedObject.FindProperty("m_StartAxis"));
            EditorGUILayout.PropertyField(this.serializedObject.FindProperty("m_ChildAlignment"));
            EditorGUILayout.PropertyField(this.serializedObject.FindProperty("_cellsPerLine"));
            EditorGUILayout.PropertyField(this.serializedObject.FindProperty("_aspectRatio"));
            GUI.enabled = false;
            EditorGUILayout.Vector2Field("Cell size", group.cellSize);
            GUI.enabled = true;
            serializedObject.ApplyModifiedProperties();

        }
    }
}
