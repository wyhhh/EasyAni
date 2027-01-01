#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EasyAniPolygon))]
public class EasyAniPolygonEditor : Editor
{
    SerializedProperty kind;

    // 移动目标：
    SerializedProperty moveTarget, rb, rb2d, rts;

    // 公共几何：
    SerializedProperty center, radius, side, sides;
    SerializedProperty outerRadius, innerRadius, points, angleDeg;

    // 运动：
    SerializedProperty speed, rounds, ease, rotationDeg, plane, reverse;

    // 其他：
    SerializedProperty advanced;

    void OnEnable()
    {
        kind = serializedObject.FindProperty(nameof(EasyAniPolygon.kind));

        moveTarget = serializedObject.FindProperty(nameof(EasyAniPolygon.target));
        rb = serializedObject.FindProperty(nameof(EasyAniPolygon.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniPolygon.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniPolygon.rts));

        center = serializedObject.FindProperty(nameof(EasyAniPolygon.center));
        radius = serializedObject.FindProperty(nameof(EasyAniPolygon.radius));
        side = serializedObject.FindProperty(nameof(EasyAniPolygon.side));
        sides = serializedObject.FindProperty(nameof(EasyAniPolygon.sides));

        outerRadius = serializedObject.FindProperty(nameof(EasyAniPolygon.outerRadius));
        innerRadius = serializedObject.FindProperty(nameof(EasyAniPolygon.innerRadius));
        points = serializedObject.FindProperty(nameof(EasyAniPolygon.points));
        angleDeg = serializedObject.FindProperty(nameof(EasyAniPolygon.angleDeg));

        speed = serializedObject.FindProperty(nameof(EasyAniPolygon.speed));
        rounds = serializedObject.FindProperty(nameof(EasyAniPolygon.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniPolygon.ease));
        rotationDeg = serializedObject.FindProperty(nameof(EasyAniPolygon.rotationDeg));
        plane = serializedObject.FindProperty(nameof(EasyAniPolygon.plane));
        reverse = serializedObject.FindProperty(nameof(EasyAniPolygon.reverse));

        advanced = serializedObject.FindProperty(nameof(EasyAniPolygon.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(kind);

        // 按 kind 显示必要的几何字段：
        var k = (PolygonKind)kind.enumValueIndex;

        switch (k)
        {
            case PolygonKind.RegularPolygon:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(radius);
                EditorGUILayout.PropertyField(sides);
                break;

            case PolygonKind.RegularPolygonBySide:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(side);
                EditorGUILayout.PropertyField(sides);
                break;

            case PolygonKind.Pentagon:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(radius);
                break;

            case PolygonKind.PentagonBySide:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(side);
                break;

            case PolygonKind.Hexagon:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(radius);
                break;

            case PolygonKind.HexagonBySide:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(side);
                break;

            case PolygonKind.Octagon:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(radius);
                break;

            case PolygonKind.OctagonBySide:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(side);
                break;

            case PolygonKind.Star:
                DrawCenter("center");
                EditorGUILayout.PropertyField(outerRadius);
                EditorGUILayout.PropertyField(innerRadius);
                EditorGUILayout.PropertyField(points);
                break;

            case PolygonKind.StarByAngle:
                DrawCenter("center");
                EditorGUILayout.PropertyField(outerRadius);
                EditorGUILayout.PropertyField(innerRadius);
                EditorGUILayout.PropertyField(angleDeg);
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
        EditorGUILayout.PropertyField(speed);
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