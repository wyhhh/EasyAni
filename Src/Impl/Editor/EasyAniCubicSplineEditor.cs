#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;

[CustomEditor(typeof(EasyAniCubicSpline))]
public class EasyAniCubicSplineEditor : Editor
{
    SerializedProperty autoFind, parent, points, closed;
    SerializedProperty moveTarget, rb, rb2d, rts;
    SerializedProperty arcSamples, useArcTable;
    SerializedProperty rounds, ease, time, local, reverse, advanced;

    void OnEnable()
    {
        autoFind = serializedObject.FindProperty(nameof(EasyAniCubicSpline.autoFind));
        parent = serializedObject.FindProperty(nameof(EasyAniCubicSpline.parent));
        points = serializedObject.FindProperty(nameof(EasyAniCubicSpline.points));
        closed = serializedObject.FindProperty(nameof(EasyAniCubicSpline.closed));

        moveTarget = serializedObject.FindProperty(nameof(EasyAniCubicSpline.target));
        rb = serializedObject.FindProperty(nameof(EasyAniCubicSpline.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniCubicSpline.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniCubicSpline.rts));

        arcSamples = serializedObject.FindProperty(nameof(EasyAniCubicSpline.arcSamples));
        useArcTable = serializedObject.FindProperty(nameof(EasyAniCubicSpline.useArcTable));
        rounds = serializedObject.FindProperty(nameof(EasyAniCubicSpline.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniCubicSpline.ease));
        time = serializedObject.FindProperty(nameof(EasyAniCubicSpline.time));
        local = serializedObject.FindProperty(nameof(EasyAniCubicSpline.local));
        reverse = serializedObject.FindProperty(nameof(EasyAniCubicSpline.reverse));
        advanced = serializedObject.FindProperty(nameof(EasyAniCubicSpline.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(autoFind);

        if (autoFind.boolValue) EditorGUILayout.PropertyField(parent);
        else EditorGUILayout.PropertyField(points, true);

        EditorGUILayout.PropertyField(closed);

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

        EditorGUILayout.PropertyField(useArcTable);

        if (!useArcTable.boolValue)
            EditorGUILayout.PropertyField(arcSamples);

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