#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EasyAniColorHoverFx))]
public class EasyAniColorHoverFxEditor : Editor
{
    SerializedProperty useGradient;
    SerializedProperty gradient, gradientTarget;
    SerializedProperty from, to, colorTarget;
    SerializedProperty material;
    SerializedProperty time, advanced;

    void OnEnable()
    {
        useGradient = serializedObject.FindProperty(nameof(EasyAniColorHoverFx.useGradient));

        gradient = serializedObject.FindProperty(nameof(EasyAniColorHoverFx.gradient));
        gradientTarget = serializedObject.FindProperty(nameof(EasyAniColorHoverFx.gradientTarget));

        from = serializedObject.FindProperty(nameof(EasyAniColorHoverFx.from));
        to = serializedObject.FindProperty(nameof(EasyAniColorHoverFx.to));
        colorTarget = serializedObject.FindProperty(nameof(EasyAniColorHoverFx.colorTarget));

        material = serializedObject.FindProperty(nameof(EasyAniColorHoverFx.material));

        time = serializedObject.FindProperty(nameof(EasyAniColorHoverFx.time));
        advanced = serializedObject.FindProperty(nameof(EasyAniColorHoverFx.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(useGradient);

        if (useGradient.boolValue)
        {
            EditorGUILayout.PropertyField(gradient);
            EditorGUILayout.PropertyField(gradientTarget);

            if ((GradientTarget)gradientTarget.enumValueIndex == GradientTarget.Material)
                EditorGUILayout.PropertyField(material);
        }
        else
        {
            EditorGUILayout.PropertyField(from);
            EditorGUILayout.PropertyField(to);
            EditorGUILayout.PropertyField(colorTarget);

            if ((ColorTarget)colorTarget.enumValueIndex == ColorTarget.Material)
                EditorGUILayout.PropertyField(material);
        }

        EditorGUILayout.PropertyField(time);
        EditorGUILayout.PropertyField(advanced);

        serializedObject.ApplyModifiedProperties();
    }
}
#endif