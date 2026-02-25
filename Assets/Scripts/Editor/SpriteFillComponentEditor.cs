using UnityEditor;
using Utility;

[CustomEditor(typeof(SpriteFillComponent))]
public class SpriteFillComponentEditor : UnityEditor.Editor
{
    private SerializedProperty _fillOrigin;
    private SerializedProperty _fillAmount;
    private SpriteFillComponent targetObj;

    private void OnEnable()
    {
        _fillOrigin = serializedObject.FindProperty("_fillOrigin");
        _fillAmount = serializedObject.FindProperty("_fillAmount");
        targetObj = (SpriteFillComponent)target;
    }
    public override void OnInspectorGUI()
    {
        if (targetObj.Target.sharedMaterial == default || targetObj.Target.sharedMaterial.shader.name != "Enixan/SpriteFillAmount")
            EditorGUILayout.HelpBox("Wrong shader! Must be 'Enixan/SpriteFillAmount'", MessageType.Error);
        else
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(_fillOrigin);
            EditorGUILayout.PropertyField(_fillAmount);

            serializedObject.ApplyModifiedProperties();
        }
    }
}
