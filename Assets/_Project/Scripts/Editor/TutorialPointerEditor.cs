#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TutorialPointer))]
public class TutorialPointerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        var dirPropBefore = serializedObject.FindProperty("direction");
        int beforeIndex = dirPropBefore != null ? dirPropBefore.enumValueIndex : -1;

        EditorGUI.BeginChangeCheck();
        DrawDefaultInspector();
        bool changed = EditorGUI.EndChangeCheck();

        if (changed)
        {
            serializedObject.ApplyModifiedProperties();

            if (!Application.isPlaying)
            {
                var dirPropAfter = serializedObject.FindProperty("direction");
                int afterIndex = dirPropAfter != null ? dirPropAfter.enumValueIndex : -1;

                if (afterIndex != beforeIndex && afterIndex >= 0)
                {
                    // Direction changed: update preview like previous OnValidate
                    foreach (var t in targets)
                    {
                        var so = new SerializedObject(t);
                        so.Update();
                        var targetDirProp = so.FindProperty("direction");
                        var dir = (eTutorialPointerDirection)targetDirProp.enumValueIndex;

                        var pointer = (TutorialPointer)t;
                        pointer.Activate(dir);
                        EditorUtility.SetDirty(pointer);
                    }
                }
            }
        }

    }
}
#endif
