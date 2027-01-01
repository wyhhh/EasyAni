#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
#if UNITY_7000_0_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

namespace EasyAniLib
{
    internal static class EasyAniIconSetter
    {
        // 编辑器加载时自动检查并设置（只设置一次，已设置就跳过）：
        [InitializeOnLoadMethod]
        // 延迟到编辑器空闲，避免和资源导入/编译冲突：
        static void AutoSetIconOnLoad() => EditorApplication.delayCall += SetScriptIcons;

        const string IconPathBase = "Assets/EasyAni/Res/";
        const string ScriptsPathBase = "Assets/EasyAni/Src/";

        static void SetScriptIcons()
        {
            SetScriptIcon(ScriptsPathBase + "Public/MonoScripts/EasyAniCtrler.cs", IconPathBase + "CtrlerIcon.png");
            SetScriptIcon(ScriptsPathBase + "Impl/EasyAni/Scheduler/Scheduler.cs", IconPathBase + "SchedulerIcon.png");
        }

        static void SetScriptIcon(string scriptPath, string iconPath)
        {
            var importer = AssetImporter.GetAtPath(scriptPath) as MonoImporter;

            if (importer == null) return;

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
            // 图标不存在，静默跳过，不刷警告
            if (icon == null) return;

            // 如果已经设置过这个图标就跳过：
            if (importer.GetIcon() == icon) return;

            importer.SetIcon(icon);
            importer.SaveAndReimport();
        }
    }

    /// <summary>
    /// AniCtrler 的 Inspector 展示。
    /// 从 Pools.corePool.activeSet 中获取当前所有借出的 AniCore，
    /// 按 GameObject 分组显示，并提供常用的播放控制按钮。
    /// </summary>
#if UNITY_7000_0_OR_NEWER
    [AutoStaticsCleanup]
#endif
    [CustomEditor(typeof(EasyAniCtrler))]
    internal partial class EasyAniCtrlerEditor : Editor
    {
        // 每个 AniCore 的阶段编辑状态：
        struct StageEditorState
        {
            public int Index; // 当前选中的阶段下标
            public float[] GotoProgress; // 每个阶段独立的 Goto 目标值（长度对齐 stageCount）
        }

        // 折叠状态：
        static readonly Dictionary<int, bool> goFoldouts = new();
        static readonly Dictionary<AniCore, bool> aniFoldouts = new();
        static readonly Dictionary<AniCore, bool> stageFoldouts = new();
        static readonly Dictionary<AniCore, bool> overallFoldouts = new();
        static readonly Dictionary<AniCore, bool> stageCtrlFoldouts = new();

        // 阶段编辑状态：
        static readonly Dictionary<AniCore, StageEditorState> stageStates = new();

        // 全局 Step / Fps 缓存：
        static readonly Dictionary<AniCore, bool> overallStepMode = new();
        static readonly Dictionary<AniCore, float> overallStepValue = new();
        static readonly Dictionary<AniCore, float> overallFpsValue = new();

        // 阶段 Step / Fps 模式：
        static readonly Dictionary<AniCore, bool> stageStepMode = new();

        // 整体控制里的 BreakLoop 输入缓存：
        static readonly Dictionary<AniCore, string> overallBreakLoopId = new();

        // 整体控制里的 BreakCLoop 输入缓存：
        static readonly Dictionary<AniCore, string> overallBreakCLoopId = new();

        // Chain 配色：
        static readonly Color ChainColor = new(1f, 0.65f, 0.2f); // 橙色

        // 懒加载 style（避免 static 初始化时 GUI.skin 不可用）：
        static GUIStyle _chainTitleStyle;
        static GUIStyle _chainButtonStyle;

        static GUIStyle ChainTitleStyle
        {
            get
            {
                _chainTitleStyle ??= new GUIStyle(EditorStyles.boldLabel)
                {
                    richText = true,
                    normal = { textColor = ChainColor },
                };

                return _chainTitleStyle;
            }
        }

        static GUIStyle ChainButtonStyle
        {
            get
            {
                _chainButtonStyle ??= new GUIStyle(GUI.skin.button)
                {
                    normal = { textColor = ChainColor },
                    fontStyle = FontStyle.Bold,
                };

                return _chainButtonStyle;
            }
        }

        // 一些公共 GUIContent，避免每帧重复创建：
        static readonly GUIContent DurationLabel = new("Duration", "当前阶段的持续时间。");
        static readonly GUIContent DelayLabel = new("Delay", "当前阶段的延迟秒数。0 表示无延迟。");
        static readonly GUIContent ForeProgressLabel = new("ForeProgress", "正向起始进度（0-1）。");
        static readonly GUIContent BackProgressLabel = new("BackProgress", "反向起始进度（0-1）。");
        static readonly GUIContent ForeCompleteProgressLabel = new("ForeCompleteProgress", "正向完成进度（0-1）。");
        static readonly GUIContent BackCompleteProgressLabel = new("BackCompleteProgress", "反向完成进度（0-1）。");
        static readonly GUIContent StepLabel = new("Step", "更新间隔（秒）。0 表示正常每帧更新。");
        static readonly GUIContent FpsLabel = new("Fps", "更新帧率。0 表示正常每帧更新。");
        static readonly GUIContent StepAllLabel = new("StepAll", "统一设置全部阶段的更新间隔（秒）。");
        static readonly GUIContent FpsAllLabel = new("FpsAll", "统一设置全部阶段的更新帧率。");
        static readonly GUIContent SpeedLabel = new("Speed", "当前阶段的速度。负数表示反向。");
        static readonly GUIContent SpeedAllLabel = new("Speed", "整体速度。负数表示反向。");
        static readonly GUIContent GotoLabel = new("Goto", "设置进度并立即更新 Tween。");
        static readonly GUIContent BackwardLabel = new("Backward", "当前阶段是否反向播放。");
        static readonly GUIContent BackwardAllLabel = new("BackwardAll", "所有阶段是否都反向播放。");
        static readonly GUIContent SkipDelayLabel = new("SkipDelay", "是否跳过 Delay。");
        static readonly GUIContent SkipPlayLabel = new("SkipPlay", "是否跳过 Play。");
        static readonly GUIContent IgnoreAllLabel = new("IgnoreAll", "当前阶段是否忽略全部 Tween。");
        static readonly GUIContent BreakLoopLabel = new("BreakLoop", "指定要跳出的 Loop ID。留空表示最后一个 Loop。");
        static readonly GUIContent ChainActiveLabel = new("ChainActive", "当前 AniCore 是否开启 Chain 功能。关闭后链会在当前节点中断。");
        static readonly GUIContent BreakCLoopLabel = new("BreakCLoop", "指定要跳出的 ChainLoop ID。留空表示最后一个 ChainLoop。");
        static bool showAllGroups = true;
        
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawGlobalControls();

            DrawHorizontal();

            var list = Cache.Get_OnSceneLoaded_Cache(Pools.corePool.rentSet);

            if (list == null || list.Count == 0)
            {
                GUILayout.Label("─── 没有活跃 Ani ───");
                return;
            }

            // 按 go 分组，没有 go 的放到最后：
            var byGo = new Dictionary<GameObject, List<AniCore>>();
            var noGo = new List<AniCore>();

            for (var i = 0; i < list.Count; i++)
            {
                var core = list[i];
                if (core == null) continue;

                var go = core.go;

                if (go == null) { noGo.Add(core); continue; }

                if (!byGo.TryGetValue(go, out var group))
                {
                    group = new List<AniCore>();
                    byGo[go] = group;
                }

                group.Add(core);
            }

            var style = new GUIStyle(EditorStyles.label) { richText = true };

            GUILayout.Label($"♻️ 在场 Ani 数量: {list.Count}", style);
            GUILayout.Space(4);

        // 整体折叠：所有分组
            showAllGroups = EditorGUILayout.Foldout(showAllGroups,
                $"🗂️ 全部分组（{byGo.Count + (noGo.Count > 0 ? 1 : 0)} 组）", true, EditorStyles.foldoutHeader);

            if (!showAllGroups) return;
        EditorGUI.indentLevel++;

            GUILayout.Space(2);

            var groupIndex = 0;

            foreach (var (go, cores) in byGo)
                DrawGroup(go, cores, groupIndex++, style);

            if (noGo.Count > 0)
                DrawGroup(null, noGo, groupIndex, style);

            EditorGUI.indentLevel--;
            Repaint();
        }

        static void DrawGroup(GameObject go, List<AniCore> cores, int groupIndex, GUIStyle style)
        {
            var goNotNull = go != null;
            var key = goNotNull ? go.GetHashCode() : -1;

            goFoldouts.TryAdd(key, false);

            var dot = (groupIndex & 1) == 0 ? "🔹" : "🔸";

            GUILayout.BeginHorizontal();

            var rect = EditorGUILayout.GetControlRect(GUILayout.Width(20));

            goFoldouts[key] = EditorGUI.Foldout(rect,
                goFoldouts[key],
                $"{groupIndex + 1}. 游戏物体 ({(goNotNull ? go.name : "无Go")})",
                true,
                EditorStyles.foldoutHeader);

            GUILayout.FlexibleSpace();

            var titleStyle = new GUIStyle(EditorStyles.boldLabel) { richText = true };
            GUILayout.Label($"{dot}Ani 数量: {cores.Count.ToString(),-40}", titleStyle);

            GUILayout.EndHorizontal();

            if (!goFoldouts[key]) return;

            GUILayout.Space(-4);

            EditorGUI.indentLevel++;

            for (var i = 0; i < cores.Count; i++)
            {
                var core = cores[i];
                var ani = Ani._Root(core);
                DrawAniControl(ani, core, i, style);
            }

            EditorGUI.indentLevel--;

            GUILayout.Space(4);
        }

        /// <summary>
        /// 在游戏物体标题下画一个细的整体进度条。
        /// 左边是阶段下标，中间是百分比；进度条本身只有 4px 高。
        /// </summary>
        // 圆角贴图缓存：key = (颜色, 圆角半径)，值 = 生成的贴图
        static readonly Dictionary<(Color color, int radius), Texture2D> _roundTexCache = new();

        /// <summary>
        /// 生成一张 (radius*2 + 1) x (radius*2 + 1) 的圆角矩形贴图，
        /// 中间 1px 区域会被拉伸，四角是圆角。用于画细进度条。
        /// </summary>
        static Texture2D GetRoundRectTexture(Color color, int radius)
        {
            var key = (color, radius);

            if (_roundTexCache.TryGetValue(key, out var cached) && cached != null)
                return cached;

            var size = radius * 2 + 1;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };

            var pixels = new Color[size * size];

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    // 计算像素到最近圆角圆心的距离，判断是否在圆内：
                    var cx = Mathf.Clamp(x, radius, size - 1 - radius);
                    var cy = Mathf.Clamp(y, radius, size - 1 - radius);
                    var dx = x - cx;
                    var dy = y - cy;
                    var dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // 抗锯齿：距离在 radius-0.5 ~ radius+0.5 之间做渐变：
                    var alpha = Mathf.Clamp01(radius + 0.5f - dist);

                    pixels[y * size + x] = new Color(color.r, color.g, color.b, color.a * alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            _roundTexCache[key] = tex;
            return tex;
        }

        /// <summary>
        /// 用 9-slice 的方式画圆角矩形：四角保留贴图原样，中间拉伸。
        /// 这里简化为整张拉伸（4~8px 高的细条圆角效果足够）。
        /// </summary>
        static void DrawRoundRect(Rect rect, Color color, int radius)
        {
            var tex = GetRoundRectTexture(color, radius);

            // 整张拉伸：细条高度下，圆角比例会被压扁，但视觉上仍是圆角。
            // 如果想让圆角不被拉伸变形，需要用 9-slice（GUI.DrawTextureWithTexCoords + 多次绘制），
            // 4~8px 高度下简化处理即可。
            GUI.DrawTexture(rect, tex, ScaleMode.StretchToFill, true);
        }

        /// <summary>
        /// 在单个 AniCore 的标题行下画一个细的圆角进度条。
        /// 左边是阶段下标，中间是百分比；进度条本身 6px 高。
        /// </summary>
        static void DrawCoreProgressBar(AniCore core)
        {
            if (core == null || core.stageCount == 0) return;

            var stageIdx = core.curStageIdx;
            var stage = core.stages[stageIdx];

            if (stage == null) return;

            var progress = Mathf.Clamp01(stage.progress);

            const float barHeight = 6f;
            const int radius = 3;

            GUILayout.BeginHorizontal(GUILayout.Height(14f));

            GUILayout.Label($"S{stageIdx}", EditorStyles.miniLabel, GUILayout.Width(28));

            var rowRect = EditorGUILayout.GetControlRect(false, 14f, GUILayout.ExpandWidth(true));

            var barRect = new Rect(rowRect.x, rowRect.y + (rowRect.height - barHeight) * 0.5f, rowRect.width, barHeight);

            // 底色（深蓝灰）：
            DrawRoundRect(barRect, new Color(0.14f, 0.16f, 0.22f), radius);

            var fillRect = new Rect(barRect.x, barRect.y, barRect.width * progress, barRect.height);

            if (fillRect.width > 0.01f)
                DrawRoundRect(fillRect, new Color(0, 1, 0), radius);

            GUILayout.Label($"{progress:P0}", EditorStyles.miniLabel, GUILayout.Width(40));

            GUILayout.EndHorizontal();
        }

        /* ---------------- 带背景的按钮样式工厂 ---------------- */

        // 纯色贴图缓存：同一个颜色只创建一次，避免每帧 new Texture2D。
        static readonly Dictionary<Color, Texture2D> _solidTexCache = new();

        static Texture2D GetSolidTexture(Color color)
        {
            if (_solidTexCache.TryGetValue(color, out var tex) && tex != null)
                return tex;

            tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
            };
            tex.SetPixel(0, 0, color);
            tex.Apply();

            _solidTexCache[color] = tex;
            return tex;
        }

        // 带背景的按钮样式：normal / hover / active 用同一张底色贴图，
        // 只改文字色，避免 hover 时背景跳回默认皮肤。
        static GUIStyle MakeSolidButtonStyle(Color bg, Color text, bool bold)
        {
            var tex = GetSolidTexture(bg);

            return new GUIStyle(GUI.skin.button)
            {
                normal = { background = tex, textColor = text },
                hover = { background = tex, textColor = text },
                active = { background = tex, textColor = text },
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
            };
        }


        /* ---------------- 圆角实色贴图（带状态亮度） ---------------- */

// 圆角贴图缓存：key = (颜色, 圆角半径)
        static readonly Dictionary<(Color fill, int radius), Texture2D> _roundedTexCache = new();

        /// <summary>
        /// 生成一张带抗锯齿圆角的实色贴图。
        /// 贴图尺寸 = radius * 2 + 1，四角圆角，中间 1px 拉伸，配合 9-slice 使用。
        /// </summary>
        static Texture2D GetRoundedTexture(Color fill, int radius = 4)
        {
            var key = (fill, radius);

            if (_roundedTexCache.TryGetValue(key, out var cached) && cached != null)
                return cached;

            var size = radius * 2 + 1;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };

            var pixels = new Color[size * size];

            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var cx = Mathf.Clamp(x, radius, size - 1 - radius);
                var cy = Mathf.Clamp(y, radius, size - 1 - radius);
                var dx = x - cx;
                var dy = y - cy;
                var dist = Mathf.Sqrt(dx * dx + dy * dy);

                var alpha = Mathf.Clamp01(radius + 0.5f - dist);
                pixels[y * size + x] = new Color(fill.r, fill.g, fill.b, fill.a * alpha);
            }

            tex.SetPixels(pixels);
            tex.Apply();

            _roundedTexCache[key] = tex;
            return tex;
        }

// 目标实色（贴图直接写死，不受灰底乘法限制）
        // 目标实色（贴图直写，不受灰底乘法限制）
        static readonly Color GlobalPlayBg = new(0.13f, 0.62f, 0.25f); // 深绿：进行
        static readonly Color GlobalResumeBg = new(0.18f, 0.72f, 0.30f); // 稍亮绿：恢复，和 Play 同系但更亮
        static readonly Color GlobalPauseBg = new(0.82f, 0.62f, 0.12f); // 黄橙：暂停
        static readonly Color GlobalStopBg = new(0.80f, 0.34f, 0.16f); // 红橙：停止
        static readonly Color GlobalRewindBg = new(0.26f, 0.36f, 0.50f); // 蓝灰：回退
        static readonly Color GlobalCompleteBg = new(0.22f, 0.46f, 0.48f); // 青灰：完成，和 Rewind 同系但偏青
        static readonly Color GlobalDisposeBg = new(0.72f, 0.18f, 0.18f); // 红：销毁

        static readonly Color GlobalText = new(0.97f, 0.98f, 1f);

        static GUIStyle _globalPlayStyle, _globalPauseStyle, _globalResumeStyle,
            _globalStopStyle, _globalRewindStyle, _globalCompleteStyle, _globalDisposeStyle;

        static GUIStyle GlobalPlayStyle => _globalPlayStyle ??= MakeDOTweenStyle(GlobalPlayBg, GlobalText, true);
        static GUIStyle GlobalPauseStyle => _globalPauseStyle ??= MakeDOTweenStyle(GlobalPauseBg, GlobalText, false);
        static GUIStyle GlobalResumeStyle => _globalResumeStyle ??= MakeDOTweenStyle(GlobalResumeBg, GlobalText, false);
        static GUIStyle GlobalStopStyle => _globalStopStyle ??= MakeDOTweenStyle(GlobalStopBg, GlobalText, true);
        static GUIStyle GlobalRewindStyle => _globalRewindStyle ??= MakeDOTweenStyle(GlobalRewindBg, GlobalText, false);
        static GUIStyle GlobalCompleteStyle => _globalCompleteStyle ??= MakeDOTweenStyle(GlobalCompleteBg, GlobalText, false);
        static GUIStyle GlobalDisposeStyle => _globalDisposeStyle ??= MakeDOTweenStyle(GlobalDisposeBg, GlobalText, true);

        /// <summary>
        /// 用圆角贴图 + 状态亮度差生成按钮样式。
        /// normal 用 fill，hover 提亮，active 压暗，点击有反馈。
        /// </summary>
        static GUIStyle MakeDOTweenStyle(Color fill, Color text, bool bold, int radius = 4)
        {
            var normalTex = GetRoundedTexture(fill, radius);
            var hoverTex = GetRoundedTexture(fill * 1.15f, radius);
            var activeTex = GetRoundedTexture(fill * 0.8f, radius);

            var style = new GUIStyle
            {
                font = GUI.skin.button.font,
                fontSize = GUI.skin.button.fontSize,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                border = new RectOffset(radius, radius, radius, radius),
                padding = new RectOffset(6, 6, 3, 3),
            };

            style.normal.background = normalTex;
            style.normal.textColor = text;
            style.onNormal.background = normalTex;
            style.onNormal.textColor = text;

            style.hover.background = hoverTex;
            style.hover.textColor = text;
            style.onHover.background = hoverTex;
            style.onHover.textColor = text;

            style.active.background = activeTex;
            style.active.textColor = text;
            style.onActive.background = activeTex;
            style.onActive.textColor = text;

            style.focused.background = normalTex;
            style.focused.textColor = text;
            style.onFocused.background = normalTex;
            style.onFocused.textColor = text;

            return style;
        }

        static void DrawGlobalControls()
        {
            GUILayout.Space(4);
            GUILayout.Label("🌐 全局控制", EditorStyles.boldLabel);
            GUILayout.Space(2);

            // 第一行：播放控制
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("PlayAll", GlobalPlayStyle, GUILayout.ExpandWidth(true))) EasyAni.PlayAll();
            if (GUILayout.Button("PauseAll", GlobalPauseStyle, GUILayout.ExpandWidth(true))) EasyAni.PauseAll();
            if (GUILayout.Button("ResumeAll", GlobalResumeStyle, GUILayout.ExpandWidth(true))) EasyAni.ResumeAll();
            if (GUILayout.Button("StopAll", GlobalStopStyle, GUILayout.ExpandWidth(true))) EasyAni.StopAll();

            GUILayout.EndHorizontal();

            // 第二行：状态控制
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("RewindAll", GlobalRewindStyle, GUILayout.ExpandWidth(true))) EasyAni.RewindAll();
            if (GUILayout.Button("CompleteAll", GlobalCompleteStyle, GUILayout.ExpandWidth(true))) EasyAni.CompleteAll();

            if (GUILayout.Button("DisposeAll", GlobalDisposeStyle, GUILayout.ExpandWidth(true)))
            {
                EasyAni.DisposeAll();
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(4);
        }
/* ---------------- 语义色 / 样式工厂 ---------------- */

// 语义色：
        static readonly Color GreenText = new(0.45f, 1f, 0.45f);
        static readonly Color OrangeText = new(1f, 0.72f, 0.3f);
        static readonly Color BlueText = new(0.45f, 0.75f, 1f);
        static readonly Color RedText = new(1f, 0.4f, 0.4f);

        static GUIStyle _playButtonStyle;
        static GUIStyle _resumeButtonStyle;
        static GUIStyle _pauseButtonStyle;
        static GUIStyle _stopButtonStyle;
        static GUIStyle _rewindButtonStyle;
        static GUIStyle _completeButtonStyle;
        static GUIStyle _disposeButtonStyle;

// 通用工厂：按文字色 + 是否加粗生成按钮样式（懒加载，调用方自己缓存字段）：
        static GUIStyle MakeButtonStyle(Color textColor, bool bold)
        {
            return new GUIStyle(GUI.skin.button)
            {
                normal = { textColor = textColor },
                hover = { textColor = textColor },
                active = { textColor = textColor },
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
            };
        }

        static GUIStyle PlayButtonStyle => _playButtonStyle ??= MakeButtonStyle(GreenText, true);
        static GUIStyle ResumeButtonStyle => _resumeButtonStyle ??= MakeButtonStyle(GreenText, false);
        static GUIStyle PauseButtonStyle => _pauseButtonStyle ??= MakeButtonStyle(OrangeText, false);
        static GUIStyle StopButtonStyle => _stopButtonStyle ??= MakeButtonStyle(OrangeText, true);
        static GUIStyle RewindButtonStyle => _rewindButtonStyle ??= MakeButtonStyle(BlueText, false);
        static GUIStyle CompleteButtonStyle => _completeButtonStyle ??= MakeButtonStyle(BlueText, false);
        static GUIStyle DisposeButtonStyle => _disposeButtonStyle ??= MakeButtonStyle(RedText, true);

/* ---------------- 指令控制 ---------------- */

        static void DrawCommandSection(Ani ani, AniCore core, GUIStyle style)
        {
            GUILayout.Space(4);

            GUILayout.BeginHorizontal();
            GUILayout.Label("     🎮 指令控制", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            DrawCoreStateLabel(core, style);
            GUILayout.EndHorizontal();

            GUILayout.Space(4);

            // 第一行：Play / Pause / Resume / Stop
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Play", PlayButtonStyle, GUILayout.Width(70))) ani.Play();
            if (GUILayout.Button("Pause", PauseButtonStyle, GUILayout.Width(70))) ani.Pause();
            if (GUILayout.Button("Resume", ResumeButtonStyle, GUILayout.Width(70))) ani.Resume();
            if (GUILayout.Button("Stop", StopButtonStyle, GUILayout.Width(70))) ani.Stop();

            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            // 第二行：Rewind / Complete / Dispose
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Rewind", RewindButtonStyle, GUILayout.Width(70))) ani.Rewind();
            if (GUILayout.Button("Complete", CompleteButtonStyle, GUILayout.Width(70))) ani.Complete();
            if (GUILayout.Button("Dispose", DisposeButtonStyle, GUILayout.Width(70))) ani.Dispose();

            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }

/* ---------------- 阶段按钮（缓存样式，避免每帧 new） ---------------- */

        static GUIStyle _stageBtnStyle;
        static GUIStyle _stageBtnCurrentStyle;

        static GUIStyle StageBtnStyle => _stageBtnStyle ??= new GUIStyle(GUI.skin.button);

        static GUIStyle StageBtnCurrentStyle
        {
            get
            {
                if (_stageBtnCurrentStyle == null)
                {
                    _stageBtnCurrentStyle = new GUIStyle(GUI.skin.button)
                    {
                        normal = { textColor = GreenText },
                        hover = { textColor = GreenText },
                        active = { textColor = GreenText },
                        fontStyle = FontStyle.Bold,
                    };
                }

                return _stageBtnCurrentStyle;
            }
        }

        static void DrawStageButtons(AniCore core, ref int stageIdx)
        {
            GUILayout.BeginHorizontal();

            GUILayout.Space(29);

            for (var i = 0; i < core.stageCount; i++)
            {
                var style = i == stageIdx ? StageBtnCurrentStyle : StageBtnStyle;

                if (GUILayout.Button(i.ToString(), style, GUILayout.Width(25)))
                    stageIdx = i;
            }

            GUILayout.FlexibleSpace();

            GUILayout.EndHorizontal();
        }

        /* ---------------- 分组 ---------------- */

// 每个 AniCore 的进度条显示开关：
        static readonly Dictionary<AniCore, bool> coreProgressBars = new();
        /* ---------------- Ani 控制 ---------------- */

        static void DrawAniControl(Ani ani, AniCore core, int index, GUIStyle style)
        {
            // Ani 折叠：
            aniFoldouts.TryAdd(core, false);
            coreProgressBars.TryAdd(core, true); // 默认显示

            // 每个 AniCore 自己的进度条，折叠时也显示：
            if (coreProgressBars[core]) DrawCoreProgressBar(core);

            // 标题行 = Foldout + 弹性空间 + 进度条开关
            GUILayout.BeginHorizontal();

            aniFoldouts[core] = EditorGUILayout.Foldout(aniFoldouts[core],
                $"{index + 1}) {core.name}",
                true,
                EditorStyles.foldoutHeader);

            GUILayout.FlexibleSpace();

            coreProgressBars[core] = GUILayout.Toggle(coreProgressBars[core], "进度条", GUILayout.Width(60));
            GUILayout.Space(130);

            GUILayout.EndHorizontal();

            if (!aniFoldouts[core]) return;

            EditorGUI.indentLevel++;

            GUILayout.BeginVertical(EditorStyles.helpBox);

            // 指令控制：
            DrawCommandSection(ani, core, style);

            // Chain 控制：
            if (ani.isChain)
                DrawChainSection(ani, style);

            GUILayout.EndVertical();

            // 整体控制：
            DrawFoldoutSection(core,
                overallFoldouts,
                "🎛️ 整体控制",
                () => DrawOverallControls(ani, core),
                () => ResetOverall(ani, core));

            // 阶段控制：
            var state = stageStates.GetValueOrDefault(core, new StageEditorState());

            DrawFoldoutSection(core,
                stageCtrlFoldouts,
                "🎚️ 阶段控制",
                () => DrawStageControlsInner(ani, core, ref state),
                () => ResetStage(ani, core));

            stageStates[core] = state;

            // 阶段列表：
            DrawStageList(core);

            // Ani 之间的间隔：
            GUILayout.Space(15);

            EditorGUI.indentLevel--;
        }

        static void DrawChainSection(Ani ani, GUIStyle style)
        {
            GUILayout.Space(4);
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));
            GUILayout.Space(4);

            GUILayout.BeginHorizontal();

            GUILayout.Label("     🔗 Chain 控制", ChainTitleStyle);

            GUILayout.FlexibleSpace();

            DrawChainStateLabel(ani, style);

            GUILayout.EndHorizontal();

            GUILayout.Space(4);

            // 第一行：Play / Pause / Resume / Stop
            GUILayout.BeginHorizontal();

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("PlayChain", ChainButtonStyle, GUILayout.Width(90))) ani.PlayChain();
            if (GUILayout.Button("PauseChain", ChainButtonStyle, GUILayout.Width(90))) ani.PauseChain();
            if (GUILayout.Button("ResumeChain", ChainButtonStyle, GUILayout.Width(95))) ani.ResumeChain();
            if (GUILayout.Button("StopChain", ChainButtonStyle, GUILayout.Width(90))) ani.StopChain();

            GUILayout.FlexibleSpace();

            GUILayout.EndHorizontal();

            // 第二行：Rewind / Complete / Dispose
            GUILayout.BeginHorizontal();

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("RewindChain", ChainButtonStyle, GUILayout.Width(95))) ani.RewindChain();
            if (GUILayout.Button("CompleteChain", ChainButtonStyle, GUILayout.Width(100))) ani.CompleteChain();
            if (GUILayout.Button("DisposeChain", ChainButtonStyle, GUILayout.Width(95))) ani.DisposeChain();

            GUILayout.FlexibleSpace();

            GUILayout.EndHorizontal();
        }

        static void DrawOverallControls(Ani ani, AniCore core)
        {
            // Speed：
            GUILayout.BeginHorizontal();

            var newSpeed = EditorGUILayout.FloatField(SpeedAllLabel, ani.speed);

            if (!Mathf.Approximately(newSpeed, core.config.speed))
                ani.speed = newSpeed;

            if (GUILayout.Button("Reset", GUILayout.Width(60)))
                ani.speed = 1;

            GUILayout.EndHorizontal();

            // BackwardAll：
            var backwardAll = EditorGUILayout.Toggle(BackwardAllLabel, ani.backwardAll);

            if (backwardAll != ani.backwardAll)
                ani.backwardAll = backwardAll;

            // StepAll / FpsAll：
            DrawOverallStepFpsRow(ani, core);

            // BreakLoop：
            DrawOverallBreakLoopRow(ani, core);

            // Chain 相关（仅 Chain 生命周期显示）：
            if (ani.isChain)
            {
                GUILayout.Space(6);

                GUILayout.Label("         🔗 Chain 选项", ChainTitleStyle);

                DrawOverallChainActiveRow(ani);
                DrawOverallBreakCLoopRow(ani, core);
            }
        }

        static void DrawOverallStepFpsRow(Ani ani, AniCore core)
        {
            overallStepMode.TryAdd(core, false);

            var isStep = overallStepMode[core];

            GUILayout.BeginHorizontal();

            var input = EditorGUILayout.FloatField(isStep ? StepAllLabel : FpsAllLabel,
                isStep ? overallStepValue.GetValueOrDefault(core, 0)
                    : overallFpsValue.GetValueOrDefault(core, 0));

            if (isStep)
            {
                if (!Mathf.Approximately(input, overallStepValue.GetValueOrDefault(core, 0)))
                {
                    overallStepValue[core] = input;
                    ani.StepAll(input);
                }
            }
            else
            {
                if (!Mathf.Approximately(input, overallFpsValue.GetValueOrDefault(core, 0f)))
                {
                    overallFpsValue[core] = input;
                    ani.FpsAll(input);
                }
            }

            if (GUILayout.Button("Clear", GUILayout.Width(60)))
            {
                ani.ClearStepAll();

                overallStepValue[core] = 0;
                overallFpsValue[core] = 0;
            }

            if (GUILayout.Button(isStep ? "切 Fps" : "切 Step", GUILayout.Width(70)))
                overallStepMode[core] = !overallStepMode[core];

            GUILayout.EndHorizontal();
        }

        static void DrawOverallBreakLoopRow(Ani ani, AniCore core)
        {
            GUILayout.BeginHorizontal();

            var loopId = overallBreakLoopId.GetValueOrDefault(core, string.Empty);

            var newLoopId = EditorGUILayout.TextField(BreakLoopLabel, loopId);

            if (newLoopId != loopId)
                overallBreakLoopId[core] = newLoopId;

            if (GUILayout.Button("Break", GUILayout.Width(60)))
            {
                var id = string.IsNullOrEmpty(overallBreakLoopId.GetValueOrDefault(core, string.Empty))
                    ? null
                    : overallBreakLoopId[core];

                ani.Break(id);
            }

            GUILayout.EndHorizontal();
        }

        static void DrawOverallChainActiveRow(Ani ani)
        {
            var chainActive = EditorGUILayout.Toggle(ChainActiveLabel, ani.chainActive);

            if (chainActive != ani.chainActive)
                ani.chainActive = chainActive;
        }

        static void DrawOverallBreakCLoopRow(Ani ani, AniCore core)
        {
            GUILayout.BeginHorizontal();

            var cLoopId = overallBreakCLoopId.GetValueOrDefault(core, string.Empty);

            var newCLoopId = EditorGUILayout.TextField(BreakCLoopLabel, cLoopId);

            if (newCLoopId != cLoopId)
                overallBreakCLoopId[core] = newCLoopId;

            if (GUILayout.Button("Break", GUILayout.Width(60)))
            {
                var id = string.IsNullOrEmpty(overallBreakCLoopId.GetValueOrDefault(core, string.Empty))
                    ? null
                    : overallBreakCLoopId[core];

                ani.BreakCLoop(id);
            }

            GUILayout.EndHorizontal();
        }

        /* ---------------- 阶段控制 ---------------- */

        static void DrawStageControlsInner(Ani ani, AniCore core, ref StageEditorState state)
        {
            if (core.stageCount == 0) return;

            // 确保 GotoProgress 数组长度与阶段数对齐：
            if (state.GotoProgress == null || state.GotoProgress.Length != core.stageCount)
                Array.Resize(ref state.GotoProgress, core.stageCount);

            var stageIdx = Mathf.Clamp(state.Index, 0, core.stageCount - 1);

            GUILayout.Space(6);

            // 阶段选择：
            if (core.stageCount <= 8)
                DrawStageButtons(core, ref stageIdx);
            else
                DrawStageInput(core, ref stageIdx);

            stageIdx = Mathf.Clamp(stageIdx, 0, core.stageCount - 1);

            // 只更新下标，各阶段的 GotoProgress 各自保留：
            state.Index = stageIdx;

            var stage = core.stages[stageIdx];
            var stageAni = ani[stageIdx];

            GUILayout.Space(6);

            // Duration:
            GUILayout.BeginHorizontal();

            var newDuration = EditorGUILayout.FloatField(DurationLabel, stage.duration);

            if (!Mathf.Approximately(newDuration, stage.duration) && newDuration > 0)
                stageAni.Duration(newDuration);

            GUILayout.EndHorizontal();

            // Delay：
            GUILayout.BeginHorizontal();

            var newDelay = EditorGUILayout.FloatField(DelayLabel, stage.delay);

            if (!Mathf.Approximately(newDelay, stage.delay))
                stageAni.Delay(newDelay);

            if (GUILayout.Button("Clear", GUILayout.Width(60)))
                stageAni.ClearDelay();

            GUILayout.EndHorizontal();

            // Step / Fps：
            DrawStageStepFpsRow(stageAni, core);

            // Speed：
            GUILayout.BeginHorizontal();

            var newSpeed = EditorGUILayout.FloatField(SpeedLabel, stage.config.speed);

            if (!Mathf.Approximately(newSpeed, stage.config.speed))
                stageAni.StageSpeed(newSpeed);

            if (GUILayout.Button("Reset", GUILayout.Width(60)))
                stageAni.StageSpeed(1f);

            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            // Goto（当前阶段独立的 GotoProgress，不随 progress 同步）：
            var gotoProgress = state.GotoProgress[stageIdx];

            var newGotoProgress = EditorGUILayout.Slider(GotoLabel, gotoProgress, 0f, 1f);

            if (!Mathf.Approximately(newGotoProgress, gotoProgress))
            {
                state.GotoProgress[stageIdx] = newGotoProgress;

                stageAni.Goto(newGotoProgress);
            }

            // ForeProgress：
            GUILayout.BeginHorizontal();

            var newFore = EditorGUILayout.FloatField(ForeProgressLabel, stageAni.foreStartProgress);

            if (!Mathf.Approximately(newFore, stageAni.foreStartProgress))
                stageAni.foreStartProgress = newFore;

            if (GUILayout.Button("Clear", GUILayout.Width(60)))
                stageAni.ClearForeStartProgress();

            GUILayout.EndHorizontal();

            // BackProgress：
            GUILayout.BeginHorizontal();

            var newBack = EditorGUILayout.FloatField(BackProgressLabel, stageAni.backStartProgress);

            if (!Mathf.Approximately(newBack, stageAni.backStartProgress))
                stageAni.backStartProgress = newBack;

            if (GUILayout.Button("Clear", GUILayout.Width(60)))
                stageAni.ClearBackStartProgress();

            GUILayout.EndHorizontal();

            // ForeCompleteProgress：
            GUILayout.BeginHorizontal();

            newFore = EditorGUILayout.FloatField(ForeCompleteProgressLabel, stageAni.foreCompleteProgress);

            if (!Mathf.Approximately(newFore, stageAni.foreCompleteProgress))
                stageAni.foreCompleteProgress = newFore;

            if (GUILayout.Button("Clear", GUILayout.Width(60)))
                stageAni.ClearForeCompleteProgress();

            GUILayout.EndHorizontal();

            // BackCompleteProgress：
            GUILayout.BeginHorizontal();

            newBack = EditorGUILayout.FloatField(BackCompleteProgressLabel, stageAni.backCompleteProgress);

            if (!Mathf.Approximately(newBack, stageAni.backCompleteProgress))
                stageAni.backCompleteProgress = newBack;

            if (GUILayout.Button("Clear", GUILayout.Width(60)))
                stageAni.ClearBackCompleteProgress();

            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            // Backward：
            var backward = EditorGUILayout.Toggle(BackwardLabel, stage.backward);

            if (backward != stage.backward)
                stageAni.Backwards(backward);
            // SkipDelay：
            var skipDelay = EditorGUILayout.Toggle(SkipDelayLabel, stage.skipDelay);

            if (skipDelay != stage.skipDelay)
                stageAni.skipDelay = skipDelay;

            // SkipPlay：
            var skipPlay = EditorGUILayout.Toggle(SkipPlayLabel, stage.skipPlay);

            if (skipPlay != stage.skipPlay)
                stageAni.skipPlay = skipPlay;

            // IgnoreAll：
            var ignoreAll = EditorGUILayout.Toggle(IgnoreAllLabel, stageAni.ignoreAll);

            if (ignoreAll != stageAni.ignoreAll)
                stageAni.ignoreAll = ignoreAll;
        }

        static void DrawStageStepFpsRow(Ani stageAni, AniCore core)
        {
            stageStepMode.TryAdd(core, false);

            var isStep = stageStepMode[core];

            GUILayout.BeginHorizontal();

            if (isStep)
            {
                var input = EditorGUILayout.FloatField(StepLabel, stageAni.step);

                if (!Mathf.Approximately(input, stageAni.step))
                    stageAni.Step(input);
            }
            else
            {
                var input = EditorGUILayout.FloatField(FpsLabel, stageAni.fps);

                if (!Mathf.Approximately(input, stageAni.fps))
                    stageAni.Fps(input);
            }

            if (GUILayout.Button("Clear", GUILayout.Width(60)))
                stageAni.ClearStep();

            if (GUILayout.Button(isStep ? "切 Fps" : "切 Step", GUILayout.Width(70)))
                stageStepMode[core] = !stageStepMode[core];

            GUILayout.EndHorizontal();
        }

        static void DrawStageList(AniCore core)
        {
            stageFoldouts.TryAdd(core, false);

            GUILayout.Space(4);

            stageFoldouts[core] = EditorGUILayout.Foldout(stageFoldouts[core],
                $"📋 阶段列表              🔹数量: {core.stageCount}",
                true,
                EditorStyles.foldoutHeader);

            if (!stageFoldouts[core]) return;

            GUILayout.Space(2);

            for (var i = 0; i < core.stageCount; i++)
            {
                var stage = core.stages[i];

                var mark = stage.isCurStage ? "👉" : "     ";

                GUILayout.Label($"        {mark} [{i}] {stage}");
            }

            GUILayout.Space(10);
        }

        /* ---------------- ResetAll ---------------- */

        static void ResetOverall(Ani ani, AniCore core)
        {
            // Speed：
            ani.speed = 1;

            // BackwardAll：
            ani.backwardAll = false;

            // StepAll / FpsAll：
            ani.ClearStepAll();
            overallStepValue[core] = 0;
            overallFpsValue[core] = 0;

            // BreakLoop：
            overallBreakLoopId[core] = string.Empty;

            // Chain 相关：
            if (ani.isChain)
            {
                ani.chainActive = true;
                overallBreakCLoopId[core] = string.Empty;
            }
        }

        static void ResetStage(Ani ani, AniCore core)
        {
            if (core.stageCount == 0) return;

            // 取出/同步 state，用于重置 GotoProgress 数组：
            var s = stageStates.GetValueOrDefault(core, new StageEditorState());

            if (s.GotoProgress == null || s.GotoProgress.Length != core.stageCount)
                Array.Resize(ref s.GotoProgress, core.stageCount);

            // 所有阶段全部重置（当前选中下标不变）：
            for (var i = 0; i < core.stageCount; i++)
            {
                var stageAni = ani[i];

                stageAni.ClearDelay();
                stageAni.ClearStep();

                stageAni.StageSpeed(1f);

                stageAni.ClearForeStartProgress();
                stageAni.ClearBackStartProgress();

                stageAni.ClearForeCompleteProgress();
                stageAni.ClearBackCompleteProgress();

                stageAni.Backwards(false);
                stageAni.skipDelay = false;
                stageAni.skipPlay = false;
                stageAni.ignoreAll = false;

                // Goto 手动的目标值重置为 0：
                s.GotoProgress[i] = 0f;
            }

            stageStates[core] = s;
        }

        /* ---------------- 通用 ---------------- */

        /// <summary>
        /// 绘制一个可折叠的板块。
        /// </summary>
        static void DrawFoldoutSection(AniCore core,
            Dictionary<AniCore, bool> foldouts,
            string title,
            Action drawContent,
            Action resetAll = null)
        {
            foldouts.TryAdd(core, false);

            GUILayout.Space(4);

            // 有 ResetAll 时，标题行 = Foldout + 弹性空间 + 按钮；
            // 没有时保持原样。
            if (resetAll == null)
            {
                foldouts[core] = EditorGUILayout.Foldout(foldouts[core],
                    title,
                    true,
                    EditorStyles.foldoutHeader);
            }
            else
            {
                GUILayout.BeginHorizontal();

                foldouts[core] = EditorGUILayout.Foldout(foldouts[core],
                    title,
                    true,
                    EditorStyles.foldoutHeader);

                GUILayout.FlexibleSpace();

                if (GUILayout.Button("ResetAll", GUILayout.Width(70)))
                    resetAll();

                GUILayout.EndHorizontal();
            }

            if (!foldouts[core]) return;

            GUILayout.Space(2);

            drawContent();

            GUILayout.Space(2);
        }

        static void DrawCoreStateLabel(AniCore core, GUIStyle style)
        {
            var state = core.coreState;

            var (icon, color) = state switch
            {
                CoreState.Playing => ("▶", "#81C784"),
                CoreState.Paused => ("⏸", "#FFB74D"),
                CoreState.Delaying => ("⏳", "#4FC3F7"),
                CoreState.First => ("…", "#B0BEC5"),
                CoreState.Complete => ("✔", "#90A4AE"),
                CoreState.Stopped => ("■", "#EF5350"),
                _ => ("■", "#B0BEC5"),
            };

            GUILayout.Label($"<color={color}>{icon} {state,stateRightMargin}</color>", style);
        }

        const int stateRightMargin = -20;

        static void DrawChainStateLabel(Ani ani, GUIStyle style)
        {
            var state = ani.chainState;

            var (icon, color) = state switch
            {
                ChainState.Playing => ("▶", "#81C784"),
                ChainState.Paused => ("⏸", "#FFB74D"),
                _ => ("■", "#B0BEC5"),
            };

            GUILayout.Label($"<color={color}>{icon} {state,stateRightMargin}</color>", style);
        }

        static void DrawStageInput(AniCore core, ref int stageIdx)
        {
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("◀", GUILayout.Width(25))) stageIdx--;
            stageIdx = EditorGUILayout.IntField(stageIdx, GUILayout.Width(50));
            if (GUILayout.Button("▶", GUILayout.Width(25))) stageIdx++;

            GUILayout.FlexibleSpace();

            GUILayout.Label($"/ {core.stageCount - 1}", GUILayout.Width(50));

            GUILayout.EndHorizontal();
        }

        static void DrawHorizontal()
        {
            GUILayout.Space(4);
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));
            GUILayout.Space(4);
        }

        internal static void ClearStatics()
        {
            // 1) 折叠 / 状态字典：
            goFoldouts.Clear();
            aniFoldouts.Clear();
            stageFoldouts.Clear();
            overallFoldouts.Clear();
            stageCtrlFoldouts.Clear();

            stageStates.Clear();

            overallStepMode.Clear();
            overallStepValue.Clear();
            overallFpsValue.Clear();

            stageStepMode.Clear();

            overallBreakLoopId.Clear();
            overallBreakCLoopId.Clear();

            coreProgressBars.Clear();

            // 2) 样式置空，域重载后重新懒加载：
            _chainTitleStyle = null;
            _chainButtonStyle = null;

            _globalPlayStyle = null;
            _globalPauseStyle = null;
            _globalResumeStyle = null;
            _globalStopStyle = null;
            _globalRewindStyle = null;
            _globalCompleteStyle = null;
            _globalDisposeStyle = null;

            // 3) 贴图缓存：销毁 + 清空（三个缓存都要处理）：
            DestroyTexCache(_solidTexCache);
            DestroyTexCache(_roundTexCache);
            DestroyTexCache(_roundedTexCache);
            
            showAllGroups = true;
        }

        /// <summary>
        /// 销毁并清空一个贴图缓存字典，避免域重载后持有已销毁的 HideAndDontSave 贴图。
        /// </summary>
        static void DestroyTexCache<TKey>(Dictionary<TKey, Texture2D> cache)
        {
            foreach (var tex in cache.Values)
                if (tex != null)
                    DestroyImmediate(tex);

            cache.Clear();
        }
    }
}
#endif