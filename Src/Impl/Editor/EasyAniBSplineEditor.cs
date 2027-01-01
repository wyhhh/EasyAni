#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;

[CustomEditor(typeof(EasyAniBSpline))]
public class EasyAniBSplineEditor : Editor
{
    SerializedProperty autoFind, parent, points, closed;
    SerializedProperty moveTarget, rb, rb2d, rts;
    SerializedProperty arcSamples, useArcTable;
    SerializedProperty rounds, ease, time, local, reverse, advanced;

    void OnEnable()
    {
        autoFind = serializedObject.FindProperty(nameof(EasyAniBSpline.autoFind));
        parent = serializedObject.FindProperty(nameof(EasyAniBSpline.parent));
        points = serializedObject.FindProperty(nameof(EasyAniBSpline.points));
        closed = serializedObject.FindProperty(nameof(EasyAniBSpline.closed));

        moveTarget = serializedObject.FindProperty(nameof(EasyAniBSpline.target));
        rb = serializedObject.FindProperty(nameof(EasyAniBSpline.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniBSpline.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniBSpline.rts));

        arcSamples = serializedObject.FindProperty(nameof(EasyAniBSpline.arcSamples));
        useArcTable = serializedObject.FindProperty(nameof(EasyAniBSpline.useArcTable));
        rounds = serializedObject.FindProperty(nameof(EasyAniBSpline.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniBSpline.ease));
        time = serializedObject.FindProperty(nameof(EasyAniBSpline.time));
        local = serializedObject.FindProperty(nameof(EasyAniBSpline.local));
        reverse = serializedObject.FindProperty(nameof(EasyAniBSpline.reverse));
        advanced = serializedObject.FindProperty(nameof(EasyAniBSpline.advanced));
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

        EditorGUILayout.PropertyField(rounds);
        EditorGUILayout.PropertyField(ease);
        EditorGUILayout.PropertyField(time);
        EditorGUILayout.PropertyField(local);
        EditorGUILayout.PropertyField(reverse);

        EditorGUILayout.PropertyField(advanced);

        serializedObject.ApplyModifiedProperties();
    }
}
#endif