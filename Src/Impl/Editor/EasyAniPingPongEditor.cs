#if UNITY_EDITOR
using EasyAniLib;
using UnityEditor;

[CustomEditor(typeof(EasyAniPingPong))]
public class EasyAniPingPongEditor : Editor
{
    SerializedProperty autoFind, parent, a, b;
    SerializedProperty moveTarget, rb, rb2d, rts;
    SerializedProperty rounds, ease, time, advanced;

    void OnEnable()
    {
        autoFind = serializedObject.FindProperty(nameof(EasyAniPingPong.autoFind));
        parent = serializedObject.FindProperty(nameof(EasyAniPingPong.parent));
        a = serializedObject.FindProperty(nameof(EasyAniPingPong.a));
        b = serializedObject.FindProperty(nameof(EasyAniPingPong.b));

        moveTarget = serializedObject.FindProperty(nameof(EasyAniPingPong.target));
        rb = serializedObject.FindProperty(nameof(EasyAniPingPong.rb));
        rb2d = serializedObject.FindProperty(nameof(EasyAniPingPong.rb2d));
        rts = serializedObject.FindProperty(nameof(EasyAniPingPong.rts));

        rounds = serializedObject.FindProperty(nameof(EasyAniPingPong.rounds));
        ease = serializedObject.FindProperty(nameof(EasyAniPingPong.ease));
        time = serializedObject.FindProperty(nameof(EasyAniPingPong.time));
        advanced = serializedObject.FindProperty(nameof(EasyAniPingPong.advanced));
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(autoFind);
        // 同时画parent：
        EditorGUILayout.PropertyField(parent);

        if (!autoFind.boolValue)
        {
            EditorGUILayout.PropertyField(a);
            EditorGUILayout.PropertyField(b);
        }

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

        EditorGUILayout.PropertyField(rounds);
        EditorGUILayout.PropertyField(ease);
        EditorGUILayout.PropertyField(time);
        EditorGUILayout.PropertyField(advanced);

        serializedObject.ApplyModifiedProperties();
    }
}
#endif