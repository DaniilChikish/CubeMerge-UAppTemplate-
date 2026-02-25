using UnityEditor;
using UnityEditor.UI;

namespace UApp.Core.UI.Components
{
    [CustomEditor(typeof(UAppLongPressButton), true)]
    public class UAppLongPressButtonEditor : ButtonEditor
    {
        private UAppLongPressButton _horizonLongPressButton;
        private SerializedProperty _soundTypeEvent;
        private SerializedProperty _nameSound;

        protected override void OnEnable()
        {
            base.OnEnable();
            _horizonLongPressButton = target as UAppLongPressButton;
            {
                _soundTypeEvent = serializedObject.FindProperty("soundTypeEvent");
                _nameSound = serializedObject.FindProperty("nameSound");
            }  
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            serializedObject.Update();
            {
                EditorGUILayout.PropertyField(_soundTypeEvent);
                if (_horizonLongPressButton.SoundTypeEvent == SoundTypeEvent.Other)
                {
                    EditorGUILayout.PropertyField(_nameSound);
                }
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
