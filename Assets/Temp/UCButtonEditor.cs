using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

[CustomEditor(typeof(UCButton), true)]
[CanEditMultipleObjects]
public class UCButtonEditor : ButtonEditor
{
    private SerializedProperty keepClickProperty;
    private SerializedProperty pressTypeProperty;
    private SerializedProperty pressScaleXProperty;
    private SerializedProperty pressScaleYProperty;
    private SerializedProperty pressJellyMinProperty;
    private SerializedProperty pressJellyMaxProperty;
    private SerializedProperty durationProperty;
    private SerializedProperty pressCurveXProperty;
    private SerializedProperty pressCurveYProperty;
    private SerializedProperty releaseCurveXProperty;
    private SerializedProperty releaseCurveYProperty;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var button = target as UCButton;

        EditorGUILayout.PropertyField(keepClickProperty);
        EditorGUILayout.PropertyField(pressTypeProperty);

        EditorGUILayout.Space();
        EditorGUILayout.Space();
        EditorGUILayout.Space();
        EditorGUILayout.Space();
        EditorGUILayout.Space();

        switch (button.PressType)
        {
            case UCButton.eButtonPressType.Scale:

                EditorGUILayout.LabelField("Scale Type", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(pressCurveXProperty);
                EditorGUILayout.PropertyField(pressCurveYProperty);
                EditorGUILayout.PropertyField(releaseCurveXProperty);
                EditorGUILayout.PropertyField(releaseCurveYProperty);
                break;

            case UCButton.eButtonPressType.Jelly:

                EditorGUILayout.LabelField("Jelly Type", EditorStyles.boldLabel);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.PropertyField(pressJellyMinProperty);
                EditorGUILayout.PropertyField(pressJellyMaxProperty);
                EditorGUILayout.EndHorizontal();

                break;
        }

        // EditorGUILayout.PropertyField(this.durationProperty);

        serializedObject.ApplyModifiedProperties();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        keepClickProperty = serializedObject.FindProperty("isKeepClick");
        pressTypeProperty = serializedObject.FindProperty("pressType");
        pressScaleXProperty = serializedObject.FindProperty("pressScaleX");
        pressScaleYProperty = serializedObject.FindProperty("pressScaleY");
        pressJellyMinProperty = serializedObject.FindProperty("pressJellyMin");
        pressJellyMaxProperty = serializedObject.FindProperty("pressJellyMax");
        durationProperty = serializedObject.FindProperty("animDuration");
        pressCurveXProperty = serializedObject.FindProperty("pressCurveX");
        pressCurveYProperty = serializedObject.FindProperty("pressCurveY");
        releaseCurveXProperty = serializedObject.FindProperty("releaseCurveX");
        releaseCurveYProperty = serializedObject.FindProperty("releaseCurveY");
    }
}
