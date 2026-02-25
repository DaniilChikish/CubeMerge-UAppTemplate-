using UnityEditor;
using UnityEditor.UI;

namespace UApp.Core.UI.Components
{
    [CustomEditor(typeof(UAppButton), true)]
    public class UAppButtonEditor : ButtonEditor
    {
        private UAppButton _horizonButton;
        private SerializedProperty _soundTypeEvent;
        private SerializedProperty _nameSound;

        protected override void OnEnable()
        {
            base.OnEnable();
            _horizonButton = target as UAppButton;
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
                if (_horizonButton.SoundTypeEvent == SoundTypeEvent.Other)
                {
                    EditorGUILayout.PropertyField(_nameSound);
                }
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}
