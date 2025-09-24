#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace WholeMart.InGame.Effects
{
    [CustomEditor(typeof(UIEffectMoverFromWorld))]
    public class UIEffectMoverFromWorldEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.ApplyModifiedProperties();

            GUILayout.Space(10);

            if (GUILayout.Button("Fly!"))
            {
                var comp = serializedObject.targetObject;
                var flyToTarget = comp as UIEffectMoverFromWorld;
                if (flyToTarget == null) return;
                _ = flyToTarget.Launch();
            }
        }
    }
}
#endif
