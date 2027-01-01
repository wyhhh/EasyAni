#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace EasyAniLib
{
    /// <summary>
    /// __EventsListener__ 的 Inspector 展示。
    /// 只用于调试，显示各列表中注册的 AniCore 状态。
    /// </summary>
#if UNITY_7000_0_OR_NEWER
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
#endif
    [CustomEditor(typeof(EasyAni.__EventsListener__))]
    internal partial class EventsListenerEditor : Editor
    {
        static bool showEnable = true;
        static bool showDisable = true;
        static bool showDestroy = true;
        // static bool showGoAnis = true;

        public override void OnInspectorGUI()
        {
            var listener = (EasyAni.__EventsListener__)target;

            // DrawList("当前绑定的 Ani 列表：", ref showGoAnis, ref listener.goAniList_editor);
            DrawList("OnEnable:", ref showEnable, ref listener.enableList);
            DrawList("OnDisable:", ref showDisable, ref listener.disableList);
            DrawList("OnDestroy:", ref showDestroy, ref listener.destroyList);

            Repaint();
        }

        static void DrawList(string title, ref bool foldout, ref RefList<AniCore> list)
        {
            GUILayout.Space(6);

            foldout = EditorGUILayout.Foldout(foldout,
                $"{title}   🔸数量:  {list.Count} ",
                true,
                EditorStyles.foldoutHeader);

            if (!foldout) return;

            GUILayout.Space(2);

            if (list.Count == 0)
            {
                GUILayout.Label("   ─── 空 ───");
                return;
            }

            var style = new GUIStyle(EditorStyles.label) { richText = true };

            for (var i = 0; i < list.Count; i++)
            {
                var core = list[i];
                var state = core.coreState.ToString();

                GUILayout.Label($"    {i + 1} ) <color=#81C784> {core.name} </color> Hash：{core.GetHashCode()}  状态: {state}", style);
            }

            GUILayout.Space(2);
        }
    }
}
#endif