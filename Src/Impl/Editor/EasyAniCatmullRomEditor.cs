#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EasyAniCatmullRom))]
public class EasyAniCatmullRomEditor : Editor
{
    SerializedProperty autoFind, parent, points, closed, tension;
    SerializedProperty moveTarget, rb, rb2d, rts;
    SerializedProperty arcSamples, useArcTable;
    SerializedProperty time, rounds, ease, local, reverse;
    SerializedProperty advanced;

    void OnEnable()
    {
        autoFind = serializedObject.FindProperty(nameof(EasyAniCatmullRom.autoFind));
        parent = serializedObject.FindProperty(nameof(EasyAniCatmullRom.parent));
        points = serializedObject.FindProperty(nameof(EasyAniCatmullRom.points));
        closed = serializedObject.FindProperty(nameof(EasyAniCatmullRom.closed));
        tension = serializedObject.FindProperty(nameof(EasyAniCatmullRom.tension));

        moveTarget = serializedObject.FindProperty(nameof(EasyAniCatmullRom.target));
        rb = serializedObject.FindProperty(nameof(EasyAniCatmullRom.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniCatmullRom.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniCatmullRom.rts));

        arcSamples = serializedObject.FindProperty(nameof(EasyAniCatmullRom.arcSamples));
        useArcTable = serializedObject.FindProperty(nameof(EasyAniCatmullRom.useArcTable));

        time = serializedObject.FindProperty(nameof(EasyAniCatmullRom.time));
        rounds = serializedObject.FindProperty(nameof(EasyAniCatmullRom.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniCatmullRom.ease));
        local = serializedObject.FindProperty(nameof(EasyAniCatmullRom.local));
        reverse = serializedObject.FindProperty(nameof(EasyAniCatmullRom.reverse));

        advanced = serializedObject.FindProperty(nameof(EasyAniCatmullRom.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(autoFind);
        // 同时画 parent：
        EditorGUILayout.PropertyField(parent);

        if (!autoFind.boolValue)
        {
            // 手动模式：画点集。
            EditorGUILayout.PropertyField(points, true);
        }

        EditorGUILayout.PropertyField(closed);
        EditorGUILayout.PropertyField(tension);

        // 移动目标：
        EditorGUILayout.PropertyField(moveTarget);

        switch ((MoveTarget)moveTarget.enumValueIndex)
        {
            case MoveTarget.Rigidbody:
                EditorGUILayout.PropertyField(rb);
                break;

            case MoveTarget.Rigidbody2D:
                EditorGUILayout.PropertyField(rb2d);
                break;

            case MoveTarget.RectTransform:
                EditorGUILayout.PropertyField(rts);
                break;

            // Transform：不需要额外引用。
        }

        // 采样：
        EditorGUILayout.PropertyField(useArcTable);
        if (!useArcTable.boolValue)
            EditorGUILayout.PropertyField(arcSamples);

        // 运动：
        EditorGUILayout.PropertyField(time);
        EditorGUILayout.PropertyField(rounds);
        EditorGUILayout.PropertyField(ease);
        EditorGUILayout.PropertyField(local);
        EditorGUILayout.PropertyField(reverse);

        EditorGUILayout.PropertyField(advanced);

        serializedObject.ApplyModifiedProperties();
    }
}
#endif