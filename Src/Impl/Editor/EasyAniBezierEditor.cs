#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EasyAniBezier))]
public class EasyAniBezierEditor : Editor
{
    SerializedProperty curve;
    SerializedProperty moveTarget, rb, rb2d, rts;
    SerializedProperty useArcTable, arcSamples;
    SerializedProperty time, rounds, ease, local, reverse;
    SerializedProperty advanced;

    void OnEnable()
    {
        curve = serializedObject.FindProperty(nameof(EasyAniBezier.curve));

        moveTarget = serializedObject.FindProperty(nameof(EasyAniBezier.target));
        rb = serializedObject.FindProperty(nameof(EasyAniBezier.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniBezier.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniBezier.rts)); // 新增

        useArcTable = serializedObject.FindProperty(nameof(EasyAniBezier.useArcTable));
        arcSamples = serializedObject.FindProperty(nameof(EasyAniBezier.arcSamples));
        time = serializedObject.FindProperty(nameof(EasyAniBezier.time));
        rounds = serializedObject.FindProperty(nameof(EasyAniBezier.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniBezier.ease));
        local = serializedObject.FindProperty(nameof(EasyAniBezier.local));
        reverse = serializedObject.FindProperty(nameof(EasyAniBezier.reverse));
        advanced = serializedObject.FindProperty(nameof(EasyAniBezier.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(curve);

        if (curve.objectReferenceValue == null)
        {
            EditorGUILayout.HelpBox("请指定一个 BezierSO 曲线资产。", MessageType.Warning);
        }
        else
        {
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Select Curve"))
                EditorGUIUtility.PingObject(curve.objectReferenceValue);

            if (GUILayout.Button("Edit Curve"))
            {
                EditorGUIUtility.PingObject(curve.objectReferenceValue);
                Selection.activeObject = curve.objectReferenceValue;
                SceneView.RepaintAll();
            }

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.PropertyField(useArcTable);

        if (!useArcTable.boolValue)
            EditorGUILayout.PropertyField(arcSamples);

        EditorGUILayout.PropertyField(moveTarget);

        switch ((MoveTarget)moveTarget.enumValueIndex)
        {
            case MoveTarget.Rigidbody:
                EditorGUILayout.PropertyField(rb);
                break;
            case MoveTarget.Rigidbody2D:
                EditorGUILayout.PropertyField(rb2d);
                break;
            case MoveTarget.RectTransform: // 新增
                EditorGUILayout.PropertyField(rts);
                break;
            // Transform：不需要额外引用。
        }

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