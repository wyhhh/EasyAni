#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EasyAniButtonHoverFX))]
public class EasyAniButtonHoverFxEditor : Editor
{
    SerializedProperty useGradient;
    SerializedProperty imgGradient, textGradient;
    SerializedProperty imgFrom, imgTo, textFrom, textTo;
    SerializedProperty time, advanced;

    void OnEnable()
    {
        useGradient = serializedObject.FindProperty(nameof(EasyAniButtonHoverFX.useGradient));

        imgGradient = serializedObject.FindProperty(nameof(EasyAniButtonHoverFX.imgGradient));
        textGradient = serializedObject.FindProperty(nameof(EasyAniButtonHoverFX.textGradient));

        imgFrom = serializedObject.FindProperty(nameof(EasyAniButtonHoverFX.imgFrom));
        imgTo = serializedObject.FindProperty(nameof(EasyAniButtonHoverFX.imgTo));
        textFrom = serializedObject.FindProperty(nameof(EasyAniButtonHoverFX.textFrom));
        textTo = serializedObject.FindProperty(nameof(EasyAniButtonHoverFX.textTo));

        time = serializedObject.FindProperty(nameof(EasyAniButtonHoverFX.time));
        advanced = serializedObject.FindProperty(nameof(EasyAniButtonHoverFX.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(useGradient);

        if (useGradient.boolValue)
        {
            EditorGUILayout.PropertyField(imgGradient);
            EditorGUILayout.PropertyField(textGradient);
        }
        else
        {
            EditorGUILayout.PropertyField(imgFrom);
            EditorGUILayout.PropertyField(imgTo);
            EditorGUILayout.PropertyField(textFrom);
            EditorGUILayout.PropertyField(textTo);
        }

        EditorGUILayout.PropertyField(time);
        EditorGUILayout.PropertyField(advanced);

        serializedObject.ApplyModifiedProperties();
    }
}
#endif