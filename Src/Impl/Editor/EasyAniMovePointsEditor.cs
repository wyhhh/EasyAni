#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;

[CustomEditor(typeof(EasyAniMovePoints))]
public class EasyAniMovePointsEditor : Editor
{
    SerializedProperty autoFind, parent, points;
    SerializedProperty targetKind, rb, rb2d, rts;
    SerializedProperty rounds, ease, local, time, close, advanced;

    void OnEnable()
    {
        autoFind = serializedObject.FindProperty(nameof(EasyAniMovePoints.autoFind));
        parent = serializedObject.FindProperty(nameof(EasyAniMovePoints.parent));
        points = serializedObject.FindProperty(nameof(EasyAniMovePoints.points));

        targetKind = serializedObject.FindProperty(nameof(EasyAniMovePoints.target));
        rb = serializedObject.FindProperty(nameof(EasyAniMovePoints.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniMovePoints.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniMovePoints.rts));

        rounds = serializedObject.FindProperty(nameof(EasyAniMovePoints.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniMovePoints.ease));
        local = serializedObject.FindProperty(nameof(EasyAniMovePoints.local));
        time = serializedObject.FindProperty(nameof(EasyAniMovePoints.time));
        close = serializedObject.FindProperty(nameof(EasyAniMovePoints.close));
        advanced = serializedObject.FindProperty(nameof(EasyAniMovePoints.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(autoFind);
        EditorGUILayout.PropertyField(parent);

        if (!autoFind.boolValue)
        {
            // 手动模式：画点集。
            EditorGUILayout.PropertyField(points, true);
        }

        // 移动目标：
        EditorGUILayout.PropertyField(targetKind);

        switch ((MoveTarget)targetKind.enumValueIndex)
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

        EditorGUILayout.PropertyField(rounds);
        EditorGUILayout.PropertyField(ease);
        EditorGUILayout.PropertyField(local);
        EditorGUILayout.PropertyField(time);
        EditorGUILayout.PropertyField(close);
        EditorGUILayout.PropertyField(advanced);

        serializedObject.ApplyModifiedProperties();
    }
}
#endif