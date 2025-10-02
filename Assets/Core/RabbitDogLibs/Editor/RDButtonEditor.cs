using UnityEditor;
using UnityEditor.UI;

namespace RabbitDog.UIExtensions.Editor
{
    [CustomEditor(typeof(RDButton))]
    public class RDButtonEditor : ButtonEditor
    {
        private SerializedProperty isBlockDragProperty;
        private SerializedProperty useDefaultClickSoundProperty;
        private SerializedProperty defaultClickSoundTypeProperty;
        private SerializedProperty forceClickableProperty;

        protected override void OnEnable()
        {
            base.OnEnable();
            isBlockDragProperty = serializedObject.FindProperty("isBlockDrag");
            useDefaultClickSoundProperty = serializedObject.FindProperty("useDefaultClickSound");
            defaultClickSoundTypeProperty = serializedObject.FindProperty("defaultClickSoundType");
            forceClickableProperty = serializedObject.FindProperty("forceClickable");
        }

        public override void OnInspectorGUI()
        {
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(isBlockDragProperty);
            EditorGUILayout.PropertyField(useDefaultClickSoundProperty);
            EditorGUILayout.PropertyField(defaultClickSoundTypeProperty);
            EditorGUILayout.PropertyField(forceClickableProperty);
            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
            }

            base.OnInspectorGUI();
        }
    }
}
