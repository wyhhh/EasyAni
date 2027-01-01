#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EasyAniTriangle))]
public class EasyAniTriangleEditor : Editor
{
    SerializedProperty kind;

    // 移动目标：
    SerializedProperty moveTarget, rb, rb2d, rts;

    // 公共几何：
    SerializedProperty center, radius, side, baseWidth, height;
    SerializedProperty angleA, angleB, angleC;
    SerializedProperty sideA, sideB, sideC;
    SerializedProperty legA, legB;

    // 运动：
    SerializedProperty time, rounds, ease, rotationDeg, plane, reverse;

    // 其他：
    SerializedProperty advanced;

    void OnEnable()
    {
        kind = serializedObject.FindProperty(nameof(EasyAniTriangle.kind));

        moveTarget = serializedObject.FindProperty(nameof(EasyAniTriangle.target));
        rb = serializedObject.FindProperty(nameof(EasyAniTriangle.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniTriangle.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniTriangle.rts));

        center = serializedObject.FindProperty(nameof(EasyAniTriangle.center));
        radius = serializedObject.FindProperty(nameof(EasyAniTriangle.radius));
        side = serializedObject.FindProperty(nameof(EasyAniTriangle.side));
        baseWidth = serializedObject.FindProperty(nameof(EasyAniTriangle.baseWidth));
        height = serializedObject.FindProperty(nameof(EasyAniTriangle.height));

        angleA = serializedObject.FindProperty(nameof(EasyAniTriangle.angleA));
        angleB = serializedObject.FindProperty(nameof(EasyAniTriangle.angleB));
        angleC = serializedObject.FindProperty(nameof(EasyAniTriangle.angleC));

        sideA = serializedObject.FindProperty(nameof(EasyAniTriangle.sideA));
        sideB = serializedObject.FindProperty(nameof(EasyAniTriangle.sideB));
        sideC = serializedObject.FindProperty(nameof(EasyAniTriangle.sideC));

        legA = serializedObject.FindProperty(nameof(EasyAniTriangle.legA));
        legB = serializedObject.FindProperty(nameof(EasyAniTriangle.legB));

        time = serializedObject.FindProperty(nameof(EasyAniTriangle.time));
        rounds = serializedObject.FindProperty(nameof(EasyAniTriangle.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniTriangle.ease));
        rotationDeg = serializedObject.FindProperty(nameof(EasyAniTriangle.rotationDeg));
        plane = serializedObject.FindProperty(nameof(EasyAniTriangle.plane));
        reverse = serializedObject.FindProperty(nameof(EasyAniTriangle.reverse));

        advanced = serializedObject.FindProperty(nameof(EasyAniTriangle.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(kind);

        // 按 kind 显示必要的几何字段，并给 center 换成更准的 label：
        var k = (TriangleKind)kind.enumValueIndex;

        switch (k)
        {
            case TriangleKind.EquilateralByRadius:
                DrawCenter("Circumcenter");
                EditorGUILayout.PropertyField(radius);
                break;

            case TriangleKind.EquilateralBySide:
                DrawCenter("Circumcenter");
                EditorGUILayout.PropertyField(side);
                break;

            case TriangleKind.Isosceles:
                DrawCenter("BaseCenter");
                EditorGUILayout.PropertyField(baseWidth);
                EditorGUILayout.PropertyField(height);
                break;

            case TriangleKind.ByAngles:
                DrawCenter("Circumcenter");
                EditorGUILayout.PropertyField(radius);
                EditorGUILayout.PropertyField(angleA);
                EditorGUILayout.PropertyField(angleB);
                EditorGUILayout.PropertyField(angleC);
                break;

            case TriangleKind.BySides:
                DrawCenter("Centroid");
                EditorGUILayout.PropertyField(sideA);
                EditorGUILayout.PropertyField(sideB);
                EditorGUILayout.PropertyField(sideC);
                break;

            case TriangleKind.SAS:
                DrawCenter("Centroid");
                EditorGUILayout.PropertyField(sideB);
                EditorGUILayout.PropertyField(sideC);
                EditorGUILayout.PropertyField(angleA);
                break;

            case TriangleKind.ASA:
                DrawCenter("Centroid");
                EditorGUILayout.PropertyField(angleA);
                EditorGUILayout.PropertyField(angleB);
                EditorGUILayout.PropertyField(sideC);
                break;

            case TriangleKind.Right:
                DrawCenter("Circumcenter");
                EditorGUILayout.PropertyField(legA);
                EditorGUILayout.PropertyField(legB);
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