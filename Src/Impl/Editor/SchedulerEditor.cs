#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using EasyAniLib;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif
using UnityEditor;
using UnityEngine;

#if UNITY_7000_0_OR_NEWER
[AutoStaticsCleanup]
#endif
[CustomEditor(typeof(Scheduler))]
internal partial class SchedulerEditor : Editor
{
    IdxSyncList pauseList = new(10);
    Scheduler s;

    static readonly Dictionary<string, bool> groupFoldouts = new();
    static readonly Dictionary<Lifetime, bool> lifetimeFoldouts = new();
    static readonly Dictionary<string, bool> listFoldouts = new();
    static readonly Dictionary<int, bool> listenerFoldouts = new();

    static bool showCorePoolDetail, showStagePoolDetail, showCoreEventsPoolDetail,
        showGroupCorePoolDetail, showArcTablePoolDetail, showCubicSplinePoolDetail,
        showCtxPoolDetail, showVec3ListPoolDetail, showYieldPoolDetail;

    static bool showLifetimeMonitor = true, showAniGroupMonitor = true,
        showPoolStatistics = true, showEventsListenerMonitor = true;

    void Awake() => s = target as Scheduler;

    public override void OnInspectorGUI()
    {
        ShowEasyAniLogo();

        ShowList("🍎 FixedUpdate 列表:", "fixed", ref s.fixedList.list);
        DrawHorizontal();

        ShowList("🍇 Update 列表:", "update", ref s.updateList);
        DrawHorizontal();

        ShowList("🥝 LateUpdate 列表:", "late", ref s.lateList);
        DrawHorizontal();

        FillPauseList(ref s.pauseList);
        ShowList("🤖 无限 Pause 队列:", "pause", ref pauseList);
        DrawHorizontal();

        ShowLifetimeMonitor();
        DrawHorizontal();

        ShowGroupMonitor();
        DrawHorizontal();

        ShowPoolStatistics();
        DrawHorizontal();

        ShowEventsListenerMonitor();

        Repaint();
    }


    /// <summary>左 Foldout 标题 + 右数量（固定宽度右对齐）。返回最新折叠状态。</summary>
    static bool CountFoldout(bool foldout, string name, string countLabel, int count, float countWidth = 120f)
    {
        GUILayout.BeginHorizontal();

        foldout = EditorGUILayout.Foldout(foldout, name, true, EditorStyles.foldoutHeader);

        GUILayout.FlexibleSpace();
        GUILayout.Label($"{countLabel}{count,4}", EditorStyles.label, GUILayout.Width(countWidth));

        GUILayout.EndHorizontal();
        return foldout;
    }

    /// <summary>左 Label + 右数量（固定宽度右对齐）。</summary>
    static void CountRow(string label, int count, float countWidth = 60f)
    {
        GUILayout.BeginHorizontal();

        GUILayout.Label(label, EditorStyles.label);

        GUILayout.FlexibleSpace();
        GUILayout.Label($"{count,4}", EditorStyles.label, GUILayout.Width(countWidth));

        GUILayout.EndHorizontal();
    }

    /// <summary>一行池统计：Foldout 标题（左）+ 使用中/空闲（右，固定宽度）。展开后调用 drawDetail。</summary>
    static void PoolFoldout(ref bool foldout, string name, int rent, int idle, Action drawDetail)
    {
        GUILayout.BeginHorizontal();

        foldout = EditorGUILayout.Foldout(foldout, name, true, EditorStyles.foldoutHeader);

        GUILayout.FlexibleSpace();
        GUILayout.Label($"🔴使用中: {rent,4}", EditorStyles.label, GUILayout.Width(140f));
        GUILayout.Label($"🟢空闲: {idle,4}", EditorStyles.label, GUILayout.Width(180f));

        GUILayout.EndHorizontal();

        if (!foldout) return;

        GUILayout.Space(2);
        drawDetail();
        GUILayout.Space(2);
    }

    // ============================================================
    // EventsListener
    // ============================================================

    static void ShowEventsListenerMonitor()
    {
        showEventsListenerMonitor = EditorGUILayout.Foldout(showEventsListenerMonitor,
            "📡 EventsListener 监听对象监控:", true, EditorStyles.foldoutHeader);

        if (!showEventsListenerMonitor) return;

        GUILayout.Space(2);

        var map = EasyAni.listenerDict_editor;

        if (map.Count == 0)
        {
            GUILayout.Label("   ─── 无监听对象 ───");
            return;
        }

        CountRow("    🔸总游戏对象:", map.Count, 60f);
        GUILayout.Space(2);

        foreach (var pair in map)
        {
            var listener = pair.Value;
            var id = pair.Key;

            listenerFoldouts.TryAdd(id, false);

            var go = listener == null ? null : listener.gameObject;
            var goName = go == null ? "`已销毁`" : go.name;
            var count = listener == null ? 0 : listener.subscriberCount;

            listenerFoldouts[id] = CountFoldout(listenerFoldouts[id],
                $"   🔸 {goName}", "🟡订阅数: ", count);

            if (!listenerFoldouts[id]) continue;

            GUILayout.Space(2);

            if (go != null)
            {
                var selectStyle = new GUIStyle(EditorStyles.linkLabel) { richText = true };

                if (GUILayout.Button("<color=#4FC3F7>「 📌 点击跳转该 GameObject」</color>", selectStyle))
                {
                    EditorGUIUtility.PingObject(go);
                    Selection.activeGameObject = go;
                }
            }

            GUILayout.Label($"       · OnEnable:   {listener.enableList.Count} ");
            GUILayout.Label($"       · OnDisable:  {listener.disableList.Count} ");
            GUILayout.Label($"       · OnDestroy:  {listener.destroyList.Count} ");

            GUILayout.Space(2);
        }
    }

    // ============================================================
    // Lifetime
    // ============================================================

    static void ShowLifetimeMonitor()
    {
        showLifetimeMonitor = EditorGUILayout.Foldout(showLifetimeMonitor,
            "🧊 Lifetime 生命周期监控:", true, EditorStyles.foldoutHeader);

        if (!showLifetimeMonitor) return;

        GUILayout.Space(2);

        const int W = 335;

        // 前三栏：三个字典的元素数量
        CountRow("  🔸 Global 字典:", Ani.globalDictCount_editor, W);
        CountRow("  🔸 Cache 字典:", Ani.cacheDictCount_editor, W);
        CountRow("  🔸 PoolMgr 字典:", PoolMgr.poolMgrDictCount_editor, W);
        GUILayout.Space(4);

        if (Pools.corePool.rentCnt == 0)
        {
            GUILayout.Label("   ─── 无活跃 AniCore ───");
            return;
        }

        foreach (Lifetime lifetime in Enum.GetValues(typeof(Lifetime)))
        {
            lifetimeFoldouts.TryAdd(lifetime, false);

            var count = 0;

            foreach (var core in Pools.corePool.rentSet)
                if (core.lifetime == lifetime)
                    count++;

            if (count == 0) continue;

            lifetimeFoldouts[lifetime] = CountFoldout(lifetimeFoldouts[lifetime],
                $"   🔹 {lifetime}", "🟡数量: ", count, 325);

            if (!lifetimeFoldouts[lifetime]) continue;

            GUILayout.Space(2);

            foreach (var core in Pools.corePool.rentSet)
                if (core.lifetime == lifetime)
                    DrawCoreLink(core);

            GUILayout.Space(2);
        }
    }

    // ============================================================
    // Group
    // ============================================================

    static void ShowGroupMonitor()
    {
        showAniGroupMonitor = EditorGUILayout.Foldout(showAniGroupMonitor,
            "📦 Group 分组监控:", true, EditorStyles.foldoutHeader);

        if (!showAniGroupMonitor) return;

        GUILayout.Space(2);

        var allGroups = Group.GetAllGroupInfos();

        if (allGroups.Count == 0)
        {
            GUILayout.Label("   ─── 无分组 ───");
            return;
        }

        foreach (var info in allGroups)
        {
            groupFoldouts.TryAdd(info.group, false);

            groupFoldouts[info.group] = CountFoldout(groupFoldouts[info.group],
                $"    🔸 {info.group}", "🟣数量: ", info.count);

            if (!groupFoldouts[info.group]) continue;

            GUILayout.Space(2);

            foreach (var ani in Group.Get(info.group))
                DrawCoreLink(ani.core);

            GUILayout.Space(2);
        }
    }

    // ============================================================
    // Pool
    // ============================================================

    static void ShowPoolStatistics()
    {
        showPoolStatistics = EditorGUILayout.Foldout(showPoolStatistics,
            "🏞️ ObjectPool 对象池统计:", true, EditorStyles.foldoutHeader);

        if (!showPoolStatistics) return;

        GUILayout.Space(2);

        PoolFoldout(ref showCorePoolDetail, "   🔹Core",
            Pools.corePool.rentCnt, Pools.corePool.idleCnt, () =>
            {
                if (Pools.corePool.rentSet.Count == 1)
                {
                    Log.Info($"「{Time.frameCount}」 has!");
                }
                foreach (var core in Pools.corePool.rentSet)
                    DrawCoreLink(core);
            });

        PoolFoldout(ref showStagePoolDetail, "   🔹Stage",
            Pools.stagePool.rentCnt, Pools.stagePool.idleCnt, () =>
            {
                foreach (var stage in Pools.stagePool.rentSet)
                    DrawStageLink(stage);
            });

        PoolFoldout(ref showCoreEventsPoolDetail, "   🔹ColdEvents",
            Pools.coreEventsPool.rentCnt, Pools.coreEventsPool.idleCnt, () =>
            {
                foreach (var ev in Pools.coreEventsPool.rentSet)
                    DrawCoreEventsLink(ev);
            });

        PoolFoldout(ref showGroupCorePoolDetail, "   🔹Group",
            Pools.groupCorePool.rentCnt, Pools.groupCorePool.idleCnt, () =>
            {
                foreach (var gc in Pools.groupCorePool.rentSet)
                    DrawGroupCoreLink(gc);
            });

        PoolFoldout(ref showArcTablePoolDetail, "   🔹ArcTable",
            Pools.arcTablePool.rentCnt, Pools.arcTablePool.idleCnt, () =>
            {
                foreach (var at in Pools.arcTablePool.rentSet)
                    DrawArcTableLink(at);
            });

        PoolFoldout(ref showCubicSplinePoolDetail, "   🔹CubicSpline",
            Pools.cubicSplinePool.rentCnt, Pools.cubicSplinePool.idleCnt, () =>
            {
                foreach (var cs in Pools.cubicSplinePool.rentSet)
                    DrawCubicSplineLink(cs);
            });

        PoolFoldout(ref showCtxPoolDetail, "   🔹Ctx",
            Pools.ctxPool.rentCnt, Pools.ctxPool.idleCnt, () =>
            {
                foreach (var ctx in Pools.ctxPool.rentSet)
                    DrawCtxLink(ctx);
            });

        PoolFoldout(ref showVec3ListPoolDetail, "   🔹Vec3List",
            Pools.vec3ListPool.rentCnt, Pools.vec3ListPool.idleCnt, () =>
            {
                foreach (var list in Pools.vec3ListPool.rentSet)
                    DrawVec3ListLink(list);
            });
        
        PoolFoldout(ref showYieldPoolDetail, "   🔹Yield",
            Pools.yieldPool.rentCnt, Pools.yieldPool.idleCnt, () =>
            {
                foreach (var y in Pools.yieldPool.rentSet)
                    DrawYieldLink(y);
            });
    }
    /// <summary>绘制一个 AniYield 的摘要。</summary>
    static void DrawYieldLink(CtrlYield y)
    {
        if (y == null)
        {
            GUILayout.Label("        ·  `null`");
            return;
        }

        GUILayout.Label($"        ·  AniYield    指令: {y.instruction ?? "<none>"} ");
    }
    // ============================================================
    // 元素绘制
    // ============================================================

    /// <summary>绘制一个 List&lt;Vector3&gt; 的摘要（当前元素数）。</summary>
    static void DrawVec3ListLink(List<Vector3> list)
    {
        if (list == null)
        {
            GUILayout.Label("        ·  `null`");
            return;
        }

        GUILayout.Label($"        ·  Vec3List    元素数: {list.Count} ");
    }

    /// <summary>绘制一个 CubicSplineData 的摘要（段数）。</summary>
    static void DrawCubicSplineLink(CubicSplineData cs)
    {
        if (cs == null)
        {
            GUILayout.Label("        ·  `null`");
            return;
        }

        GUILayout.Label($"        ·  CubicSpline    段数: {cs.SegmentCount} ");
    }

    /// <summary>绘制一个 Ctx 的摘要。</summary>
    static void DrawCtxLink(Ctx ctx)
    {
        if (ctx == null)
        {
            GUILayout.Label("        ·  `null`");
            return;
        }

        GUILayout.Label($"        ·  Ctx: {ctx.ani.name}");
    }

    /// <summary>绘制一个 ColdEvents 的只读摘要。</summary>
    static void DrawCoreEventsLink(AniCore.ColdEvents ev)
    {
        if (ev == null)
        {
            GUILayout.Label("        ·  `null`");
            return;
        }

        GUILayout.Label($"        ·  {ev.GetType().Name} ");
    }

    /// <summary>绘制一个 GroupCore 的名称。</summary>
    static void DrawGroupCoreLink(GroupCore gc)
    {
        if (gc == null)
        {
            GUILayout.Label("        ·  `null`");
            return;
        }

        GUILayout.Label($"        ·  {gc.name} ");
    }

    /// <summary>绘制一个 ArcTable 的摘要（总弧长）。</summary>
    static void DrawArcTableLink(ArcTable at)
    {
        if (at == null)
        {
            GUILayout.Label("        ·  `null`");
            return;
        }

        GUILayout.Label($"        ·  ArcTable    总弧长: {at.totalLen:F3} ");
    }

    // ============================================================
    // 其他
    // ============================================================

    static void ShowEasyAniLogo()
    {
        GUILayout.Space(6);

        var style = new GUIStyle(EditorStyles.boldLabel) { richText = true };

        var t1 = Mathf.PingPong(Time.realtimeSinceStartup * 0.3f, 1f);
        var t2 = Mathf.PingPong(Time.realtimeSinceStartup * 0.5f + 0.35f, 1f);

        var easyColor = Color.Lerp(new Color(0.31f, 0.76f, 0.97f), new Color(0.70f, 0.53f, 1.00f), t1);
        var aniColor = Color.Lerp(new Color(1.00f, 0.72f, 0.30f), new Color(1.00f, 0.50f, 0.67f), t2);

        var easyHtml = ColorUtility.ToHtmlStringRGB(easyColor);
        var aniHtml = ColorUtility.ToHtmlStringRGB(aniColor);

        GUILayout.BeginHorizontal();

        GUILayout.Label($"<size=16><i><b>" +
                        $"<color=#{easyHtml}>⚡EASY</color>" +
                        $"<color=#{aniHtml}>ANI</color>" +
                        $"</b></i></size>", style);

        GUILayout.FlexibleSpace();

        var sloganStyle = new GUIStyle(EditorStyles.miniLabel)
        {
            richText = true,
            alignment = TextAnchor.MiddleRight,
            padding = new RectOffset(0, 0, 5, 0)
        };

        GUILayout.Label("<size=12><color=#90A4AE>Write Less, DO More</color></size>", sloganStyle);

        GUILayout.EndHorizontal();

        GUILayout.Label("<color=#F00>━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━</color>", style);

        GUILayout.Space(20);
    }

    void FillPauseList(ref IdxSyncList pauses)
    {
        pauseList.Clear();

        for (var i = 0; i < pauses.Count; i++)
            pauseList.AddImpl(pauses[i]);
    }

    static void ShowList(string title, string key, ref IdxSyncList list)
    {
        listFoldouts.TryAdd(key, true);

        listFoldouts[key] = EditorGUILayout.Foldout(listFoldouts[key], title, true, EditorStyles.foldoutHeader);

        if (!listFoldouts[key]) return;

        GUILayout.Space(2);

        if (list.Count == 0)
        {
            GUILayout.Label("   ─── 空 ───");
            return;
        }

        var richStyle = new GUIStyle(EditorStyles.label) { richText = true };

        for (var i = 0; i < list.Count; i++)
        {
            var core = list[i];

            var (stateIcon, stateColor) = core.coreState switch
            {
                CoreState.Playing => ("▶", "#81C784"),
                CoreState.Paused => ("⏸", "#FFB74D"),
                CoreState.Delaying => ("⏳", "#4FC3F7"),
                CoreState.First => ("…", "#B0BEC5"),
                CoreState.Complete => ("✔", "#90A4AE"),
                CoreState.Stopped => ("■", "#EF5350"),
                _ => ("■", "#B0BEC5"),
            };

            GUILayout.BeginHorizontal();

            DrawCoreLink(core, null, $"      {i + 1} ) ");

            GUILayout.Label($"    <color={stateColor}>{stateIcon}   {core.coreState}</color> ", richStyle);

            GUILayout.EndHorizontal();

            foreach (var stage in core)
            {
                var mark = stage.isCurStage ? "▶️" : "     ";
                GUILayout.Label($"    {mark}   {stage} ");
            }

            GUILayout.Space(3);
        }
    }

    /// <summary>绘制一个可点击跳转到对应 GameObject 的 Core 名称。</summary>
    static void DrawCoreLink(AniCore core, string color = null, string prefix = "        · ")
    {
        if (core == null)
        {
            GUILayout.Label($"{prefix} `null`");
            return;
        }

        var go = core.go;

        if (go != null)
        {
            var label = color == null
                ? $"{prefix} 🖱️ <color=#4FC3F7> {core}</color>"
                : $"{prefix} 🖱️ <color= {color} > {core}</color>";

            var style = new GUIStyle(EditorStyles.linkLabel)
            {
                richText = true,
                padding = new RectOffset(0, 0, 0, 0)
            };

            if (GUILayout.Button(label, style))
                EditorGUIUtility.PingObject(go);
        }
        else
        {
            GUILayout.Label($"{prefix}  {core}(无 go)");
        }
    }

    /// <summary>绘制一个可点击跳转到对应 GameObject 的 Stage。</summary>
    static void DrawStageLink(Stage stage)
    {
        var core = stage.core;

        if (core == null)
        {
            GUILayout.Label($"        ·  {stage} ");
            return;
        }

        var go = core.go;

        if (go != null)
        {
            var label = $"        · <color=#4FC3F7>🖱️  {core} </color>： {stage}";

            var style = new GUIStyle(EditorStyles.linkLabel)
            {
                richText = true,
                padding = new RectOffset(0, 0, 0, 0)
            };

            if (GUILayout.Button(label, style))
                EditorGUIUtility.PingObject(go);
        }
        else
        {
            GUILayout.Label($"        ·  {core} ：{stage} ");
        }
    }

    static void DrawHorizontal()
    {
        GUILayout.Space(4);
        GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));
        GUILayout.Space(4);
    }
    
    /// <summary>域重载 / 编辑器清理时清空静态状态，避免持有旧引用。</summary>
    internal static void ClearStatics()
    {
        // 1) 折叠状态字典
        groupFoldouts.Clear();
        lifetimeFoldouts.Clear();
        listFoldouts.Clear();
        listenerFoldouts.Clear();

        // 2) 池详情折叠状态（默认 false）
        showCorePoolDetail = false;
        showStagePoolDetail = false;
        showCoreEventsPoolDetail = false;
        showGroupCorePoolDetail = false;
        showArcTablePoolDetail = false;
        showCubicSplinePoolDetail = false;
        showCtxPoolDetail = false;
        showVec3ListPoolDetail = false;
        showYieldPoolDetail = false;

        // 3) 章节折叠状态（默认 true）
        showLifetimeMonitor = true;
        showAniGroupMonitor = true;
        showPoolStatistics = true;
        showEventsListenerMonitor = true;
    }
}
#endif