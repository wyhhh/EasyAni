#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EasyAniQuad))]
public class EasyAniQuadEditor : Editor
{
    SerializedProperty kind;

    // 移动目标：
    SerializedProperty moveTarget, rb, rb2d, rts;

    // 公共几何：
    SerializedProperty center, side, width, height, shear, angleDeg;
    SerializedProperty diagA, diagB, bottomWidth, topWidth, split;

    // 运动：
    SerializedProperty time, rounds, ease, rotationDeg, plane, reverse;

    // 其他：
    SerializedProperty advanced;

    void OnEnable()
    {
        kind = serializedObject.FindProperty(nameof(EasyAniQuad.kind));

        moveTarget = serializedObject.FindProperty(nameof(EasyAniQuad.target));
        rb = serializedObject.FindProperty(nameof(EasyAniQuad.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniQuad.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniQuad.rts));

        center = serializedObject.FindProperty(nameof(EasyAniQuad.center));
        side = serializedObject.FindProperty(nameof(EasyAniQuad.side));
        width = serializedObject.FindProperty(nameof(EasyAniQuad.width));
        height = serializedObject.FindProperty(nameof(EasyAniQuad.height));
        shear = serializedObject.FindProperty(nameof(EasyAniQuad.shear));
        angleDeg = serializedObject.FindProperty(nameof(EasyAniQuad.angleDeg));

        diagA = serializedObject.FindProperty(nameof(EasyAniQuad.diagA));
        diagB = serializedObject.FindProperty(nameof(EasyAniQuad.diagB));

        bottomWidth = serializedObject.FindProperty(nameof(EasyAniQuad.bottomWidth));
        topWidth = serializedObject.FindProperty(nameof(EasyAniQuad.topWidth));

        split = serializedObject.FindProperty(nameof(EasyAniQuad.split));

        time = serializedObject.FindProperty(nameof(EasyAniQuad.time));
        rounds = serializedObject.FindProperty(nameof(EasyAniQuad.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniQuad.ease));
        rotationDeg = serializedObject.FindProperty(nameof(EasyAniQuad.rotationDeg));
        plane = serializedObject.FindProperty(nameof(EasyAniQuad.plane));
        reverse = serializedObject.FindProperty(nameof(EasyAniQuad.reverse));

        advanced = serializedObject.FindProperty(nameof(EasyAniQuad.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(kind);

        // 按 kind 显示必要的几何字段：
        var k = (QuadKind)kind.enumValueIndex;

        switch (k)
        {
            case QuadKind.Square:
                DrawCenter("center");
                EditorGUILayout.PropertyField(side);
                break;

            case QuadKind.Rectangle:
                DrawCenter("center");
                EditorGUILayout.PropertyField(width);
                EditorGUILayout.PropertyField(height);
                break;

            case QuadKind.Parallelogram:
                DrawCenter("center");
                EditorGUILayout.PropertyField(width);
                EditorGUILayout.PropertyField(height);
                EditorGUILayout.PropertyField(shear);
                break;

            case QuadKind.ParallelogramByAngle:
                DrawCenter("center");
                EditorGUILayout.PropertyField(width);
                EditorGUILayout.PropertyField(height);
                EditorGUILayout.PropertyField(angleDeg);
                break;

            case QuadKind.Rhombus:
                DrawCenter("center");
                EditorGUILayout.PropertyField(diagA);
                EditorGUILayout.PropertyField(diagB);
                break;

            case QuadKind.Trapezoid:
                DrawCenter("center");
                EditorGUILayout.PropertyField(bottomWidth);
                EditorGUILayout.PropertyField(topWidth);
                EditorGUILayout.PropertyField(height);
                break;

            case QuadKind.RightTrapezoid:
                DrawCenter("center");
                EditorGUILayout.PropertyField(bottomWidth);
                EditorGUILayout.PropertyField(topWidth);
                EditorGUILayout.PropertyField(height);
                break;

            case QuadKind.Kite:
                DrawCenter("center");
                EditorGUILayout.PropertyField(diagA);
                EditorGUILayout.PropertyField(diagB);
                EditorGUILayout.PropertyField(split);
                break;
        }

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

        // 运动参数：
        EditorGUILayout.PropertyField(time);
        EditorGUILayout.PropertyField(rounds);
        EditorGUILayout.PropertyField(ease);
        EditorGUILayout.PropertyField(rotationDeg);
        EditorGUILayout.PropertyField(plane);
        EditorGUILayout.PropertyField(reverse);

        EditorGUILayout.PropertyField(advanced);

        serializedObject.ApplyModifiedProperties();
    }

    // 用指定 label 画 center 字段：
    void DrawCenter(string label)
    {
        EditorGUILayout.PropertyField(center, new GUIContent(label));
    }
}
#endif