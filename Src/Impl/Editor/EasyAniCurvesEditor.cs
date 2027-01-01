#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EasyAniCurves))]
public class EasyAniCurvesEditor : Editor
{
    SerializedProperty kind;

    // 移动目标：
    SerializedProperty moveTarget, rb, rb2d, rts;

    // 公共几何：
    SerializedProperty center, radius, diameter;
    SerializedProperty pointA, pointB;
    SerializedProperty p0, p1, p2, through;
    SerializedProperty startAngleDeg, endAngleDeg;
    SerializedProperty radiusX, radiusY;
    SerializedProperty startRadius, endRadius, turns;
    SerializedProperty axis, height;
    SerializedProperty width, amplitude, waves, teeth;
    SerializedProperty rectWidth, rectHeight, cornerRadius;

    // 采样：
    SerializedProperty arcSamples, useArcTable;

    // 运动：
    SerializedProperty time, rounds, ease, rotationDeg, clockwise, plane, local, reverse;

    // 其他：
    SerializedProperty advanced;

    void OnEnable()
    {
        kind = serializedObject.FindProperty(nameof(EasyAniCurves.kind));

        moveTarget = serializedObject.FindProperty(nameof(EasyAniCurves.target));
        rb = serializedObject.FindProperty(nameof(EasyAniCurves.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniCurves.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniCurves.rts));

        center = serializedObject.FindProperty(nameof(EasyAniCurves.center));
        radius = serializedObject.FindProperty(nameof(EasyAniCurves.radius));
        diameter = serializedObject.FindProperty(nameof(EasyAniCurves.diameter));
        pointA = serializedObject.FindProperty(nameof(EasyAniCurves.pointA));
        pointB = serializedObject.FindProperty(nameof(EasyAniCurves.pointB));
        p0 = serializedObject.FindProperty(nameof(EasyAniCurves.p0));
        p1 = serializedObject.FindProperty(nameof(EasyAniCurves.p1));
        p2 = serializedObject.FindProperty(nameof(EasyAniCurves.p2));
        through = serializedObject.FindProperty(nameof(EasyAniCurves.through));
        startAngleDeg = serializedObject.FindProperty(nameof(EasyAniCurves.startAngleDeg));
        endAngleDeg = serializedObject.FindProperty(nameof(EasyAniCurves.endAngleDeg));
        radiusX = serializedObject.FindProperty(nameof(EasyAniCurves.radiusX));
        radiusY = serializedObject.FindProperty(nameof(EasyAniCurves.radiusY));
        startRadius = serializedObject.FindProperty(nameof(EasyAniCurves.startRadius));
        endRadius = serializedObject.FindProperty(nameof(EasyAniCurves.endRadius));
        turns = serializedObject.FindProperty(nameof(EasyAniCurves.turns));
        axis = serializedObject.FindProperty(nameof(EasyAniCurves.axis));
        height = serializedObject.FindProperty(nameof(EasyAniCurves.height));
        width = serializedObject.FindProperty(nameof(EasyAniCurves.width));
        amplitude = serializedObject.FindProperty(nameof(EasyAniCurves.amplitude));
        waves = serializedObject.FindProperty(nameof(EasyAniCurves.waves));
        teeth = serializedObject.FindProperty(nameof(EasyAniCurves.teeth));
        rectWidth = serializedObject.FindProperty(nameof(EasyAniCurves.rectWidth));
        rectHeight = serializedObject.FindProperty(nameof(EasyAniCurves.rectHeight));
        cornerRadius = serializedObject.FindProperty(nameof(EasyAniCurves.cornerRadius));

        arcSamples = serializedObject.FindProperty(nameof(EasyAniCurves.arcSamples));
        useArcTable = serializedObject.FindProperty(nameof(EasyAniCurves.useArcTable));

        time = serializedObject.FindProperty(nameof(EasyAniCurves.time));
        rounds = serializedObject.FindProperty(nameof(EasyAniCurves.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniCurves.ease));
        rotationDeg = serializedObject.FindProperty(nameof(EasyAniCurves.rotationDeg));
        clockwise = serializedObject.FindProperty(nameof(EasyAniCurves.clockwise));
        plane = serializedObject.FindProperty(nameof(EasyAniCurves.plane));
        local = serializedObject.FindProperty(nameof(EasyAniCurves.local));
        reverse = serializedObject.FindProperty(nameof(EasyAniCurves.reverse));

        advanced = serializedObject.FindProperty(nameof(EasyAniCurves.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(kind);

        // 按 kind 显示必要的几何字段：
        var k = (CurveKind)kind.enumValueIndex;

        switch (k)
        {
            case CurveKind.Circle:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(radius);
                break;

            case CurveKind.CircleByDiameter:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(diameter);
                break;

            case CurveKind.CircleByTwoPoints:
                EditorGUILayout.PropertyField(pointA);
                EditorGUILayout.PropertyField(pointB);
                break;

            case CurveKind.CircleByThreePoints:
                EditorGUILayout.PropertyField(p0);
                EditorGUILayout.PropertyField(p1);
                EditorGUILayout.PropertyField(p2);
                break;

            case CurveKind.CircleThroughPoint:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(through);
                break;

            case CurveKind.Arc:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(radius);
                EditorGUILayout.PropertyField(startAngleDeg);
                EditorGUILayout.PropertyField(endAngleDeg);
                break;

            case CurveKind.Sector:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(radius);
                EditorGUILayout.PropertyField(startAngleDeg);
                EditorGUILayout.PropertyField(endAngleDeg);
                break;

            case CurveKind.CircleSegment:
                DrawCenter("circumcenter");
                EditorGUILayout.PropertyField(radius);
                EditorGUILayout.PropertyField(startAngleDeg);
                EditorGUILayout.PropertyField(endAngleDeg);
                break;

            case CurveKind.Ellipse:
                DrawCenter("center");
                EditorGUILayout.PropertyField(radiusX);
                EditorGUILayout.PropertyField(radiusY);
                break;

            case CurveKind.Spiral:
                DrawCenter("center");
                EditorGUILayout.PropertyField(startRadius);
                EditorGUILayout.PropertyField(endRadius);
                EditorGUILayout.PropertyField(turns);
                break;

            case CurveKind.CylindricalSpiral:
                DrawCenter("center（底面圆心）");
                EditorGUILayout.PropertyField(axis);
                EditorGUILayout.PropertyField(radius);
                EditorGUILayout.PropertyField(turns);
                EditorGUILayout.PropertyField(height);
                break;

            case CurveKind.Wave:
                DrawCenter("center");
                EditorGUILayout.PropertyField(width);
                EditorGUILayout.PropertyField(amplitude);
                EditorGUILayout.PropertyField(waves);
                break;

            case CurveKind.Zigzag:
                DrawCenter("center");
                EditorGUILayout.PropertyField(width);
                EditorGUILayout.PropertyField(amplitude);
                EditorGUILayout.PropertyField(teeth);
                break;

            case CurveKind.RoundedRectangle:
                DrawCenter("center");
                EditorGUILayout.PropertyField(rectWidth);
                EditorGUILayout.PropertyField(rectHeight);
                EditorGUILayout.PropertyField(cornerRadius);
                break;
        }

        // 采样参数（只有「不等长」的形状才显示）：
        if (NeedsArcSamples(k))
        {
            EditorGUILayout.PropertyField(useArcTable);

            if (!useArcTable.boolValue)
                EditorGUILayout.PropertyField(arcSamples);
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
        EditorGUILayout.PropertyField(clockwise);
        EditorGUILayout.PropertyField(plane);
        EditorGUILayout.PropertyField(local);
        EditorGUILayout.PropertyField(reverse);

        EditorGUILayout.PropertyField(advanced);

        serializedObject.ApplyModifiedProperties();
    }

    // 判断某个 kind 是否需要弧长采样：
    static bool NeedsArcSamples(CurveKind k)
    {
        return k switch
        {
            CurveKind.Circle => false,
            CurveKind.CircleByDiameter => false,
            CurveKind.CircleByTwoPoints => false,
            CurveKind.CircleByThreePoints => false,
            CurveKind.CircleThroughPoint => false,
            CurveKind.Arc => false,
            CurveKind.Sector => true,
            CurveKind.CircleSegment => true,
            CurveKind.Ellipse => true,
            CurveKind.Spiral => true,
            CurveKind.CylindricalSpiral => true,
            CurveKind.Wave => true,
            CurveKind.Zigzag => true,
            CurveKind.RoundedRectangle => true,
            _ => false,
        };
    }

    // 用指定 label 画 center 字段：
    void DrawCenter(string label)
    {
        EditorGUILayout.PropertyField(center, new GUIContent(label));
    }
}
#endif