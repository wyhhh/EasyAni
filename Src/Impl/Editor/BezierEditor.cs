#if UNITY_EDITOR

using EasyAniLib;
using UnityEditor;
using UnityEngine;
using Event = UnityEngine.Event;
using Plane = UnityEngine.Plane;

[CustomEditor(typeof(BezierSO))]
public class BezierSOEditor : Editor
{
    BezierSO curve;

    // 工具模式：
    enum EditMode { Select, Add, Delete, MoveAll }

    EditMode mode = EditMode.Select;

    // 编辑平面（影响吸附轴与可选的拖动投影，不改曲线数据）：
    enum EditPlane { XY, XZ, YZ }

    EditPlane _plane = EditPlane.XY;

    // 拖动投影是否用“编辑平面”（false 用相机平面，拖动方向更直观）：
    bool _projectToEditPlane;

    // 是否显示中点加按钮（EditorPrefs 持久化）：
    const string ShowAddButtonsKey = "EasyAni.BezierSOEditor.ShowAddButtons";

    bool showAddButtons
    {
        get => EditorPrefs.GetBool(ShowAddButtonsKey, true);
        set => EditorPrefs.SetBool(ShowAddButtonsKey, value);
    }

    // 线条粗细（EditorPrefs 持久化）：
    const string LineThicknessKey = "EasyAni.BezierSOEditor.LineThickness";

    float lineThickness
    {
        get => EditorPrefs.GetFloat(LineThicknessKey, 2f);
        set => EditorPrefs.SetFloat(LineThicknessKey, value);
    }

    // 当前选中的点：
    int selected = -1;

    // 尺寸：
    const float PointSize = 0.1f;
    const float TangentSize = 0.05f;
    const float AddBtnSize = 0.08f;
    const float DelBtnSize = 0.12f;

    // 拖动点：
    int dragging = -1;

    // Both Mode 编辑状态：
    AniTangentMode _bothMode = AniTangentMode.Mirrored;
    int _bothModeOwner = -1;

    // 整体位移偏移量（Inspector 用）：
    Vector3 _offset;

    // 已经实际加到曲线上的偏移（实时拖动时累加"增量"而非"全值"）：
    Vector3 _lastAppliedOffset;

    // 本次连续交互是否已记过一条 Undo（合并一次拖动的撤销记录）：
    bool _offsetUndoTaken;

    void OnEnable()
    {
        curve = (BezierSO)target;
        SceneView.duringSceneGui += OnSceneGUICb;

        // 切换选中对象时重置增量基准，避免与曲线真实位置对不上：
        _offset = Vector3.zero;
        _lastAppliedOffset = Vector3.zero;
        _offsetUndoTaken = false;
    }

    void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUICb;
    }

    // ============================================================
    // Inspector
    // ============================================================

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("编辑工具", EditorStyles.boldLabel);

        // 工具模式：
        mode = (EditMode)GUILayout.Toolbar((int)mode, new[] { "选择 (Q)", "添加 (W)", "删除 (E)", "整体 (R)" });

        // 编辑平面与投影：
        _plane = (EditPlane)EditorGUILayout.EnumPopup("编辑平面", _plane);
        _projectToEditPlane = EditorGUILayout.Toggle("拖动投影到编辑平面", _projectToEditPlane);
        showAddButtons = EditorGUILayout.Toggle("显示加点按钮", showAddButtons);
        lineThickness = EditorGUILayout.Slider("线条粗细", lineThickness, 1f, 10f);

        EditorGUILayout.Space();

        if (selected >= 0 && selected < curve.points.Count)
        {
            EditorGUILayout.LabelField($"选中: P{selected}", EditorStyles.boldLabel);

            var p = curve.points[selected];

            // ---------------- Position ----------------

            var newPos = EditorGUILayout.Vector3Field("Position", p.position);

            if (newPos != p.position)
            {
                Undo.RecordObject(curve, "Modify Position");
                p.position = newPos;
                curve.points[selected] = p;
                curve.MarkDirty();
                SceneView.RepaintAll();
            }
            // ---------------- 切线长度 ----------------

            var inLen = p.inTangent.magnitude;
            var outLen = p.outTangent.magnitude;

            var newInLen = EditorGUILayout.FloatField("In Tangent", inLen);

            if (!Mathf.Approximately(newInLen, inLen))
            {
                Undo.RecordObject(curve, "Modify In Tangent Length");

                p = curve.points[selected];

                var dir = p.inTangent.sqrMagnitude > 1e-10f ? p.inTangent.normalized : Vector3.left;
                p.inTangent = dir * Mathf.Max(0f, newInLen);

                ApplyTangentRelation(ref p, isIn: true);

                curve.points[selected] = p;
                curve.MarkDirty();
                SceneView.RepaintAll();
            }

            var newOutLen = EditorGUILayout.FloatField("Out Tangent", outLen);

            if (!Mathf.Approximately(newOutLen, outLen))
            {
                Undo.RecordObject(curve, "Modify Out Tangent Length");

                p = curve.points[selected];

                var dir = p.outTangent.sqrMagnitude > 1e-10f ? p.outTangent.normalized : Vector3.right;
                p.outTangent = dir * Mathf.Max(0f, newOutLen);

                ApplyTangentRelation(ref p, isIn: false);

                curve.points[selected] = p;
                curve.MarkDirty();
                SceneView.RepaintAll();
            }
            // ---------------- In Mode ----------------

            var newInMode = (AniTangentMode)EditorGUILayout.EnumPopup("In Mode", p.inMode);

            if (newInMode != p.inMode)
            {
                Undo.RecordObject(curve, "Modify In Mode");
                p.inMode = newInMode;
                curve.points[selected] = p;
                curve.MarkDirty();
                SceneView.RepaintAll();
            }

            // ---------------- Out Mode ----------------

            var newOutMode = (AniTangentMode)EditorGUILayout.EnumPopup("Out Mode", p.outMode);

            if (newOutMode != p.outMode)
            {
                Undo.RecordObject(curve, "Modify Out Mode");
                p.outMode = newOutMode;
                curve.points[selected] = p;
                curve.MarkDirty();
                SceneView.RepaintAll();
            }

            // ---------------- Both Mode（自动 + Apply 兜底） ----------------

            if (_bothModeOwner != selected)
            {
                _bothModeOwner = selected;
                _bothMode = p.inMode;
            }

            EditorGUILayout.BeginHorizontal();

            EditorGUI.BeginChangeCheck();

            _bothMode = (AniTangentMode)EditorGUILayout.EnumPopup("Both Mode", _bothMode);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(curve, "Set Both Mode");

                p = curve.points[selected];
                p.inMode = _bothMode;
                p.outMode = _bothMode;
                curve.points[selected] = p;

                curve.MarkDirty();
                SceneView.RepaintAll();
            }

            if (GUILayout.Button("Apply", GUILayout.Width(60)))
            {
                Undo.RecordObject(curve, "Set Both Mode");

                p = curve.points[selected];
                p.inMode = _bothMode;
                p.outMode = _bothMode;
                curve.points[selected] = p;

                curve.MarkDirty();
                SceneView.RepaintAll();
            }

            EditorGUILayout.EndHorizontal();

           
        }

        EditorGUILayout.Space();

        // ---------------- 整体位移（实时拖动生效） ----------------

        EditorGUILayout.LabelField("整体位移", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        var newOffset = EditorGUILayout.Vector3Field("Offset", _offset);

        if (EditorGUI.EndChangeCheck())
        {
            if (curve.points.Count > 0)
            {
                // 一次连续拖拽只记一条 Undo：
                if (GUIUtility.hotControl == 0 || !_offsetUndoTaken)
                {
                    Undo.RecordObject(curve, "Offset All Points");
                    _offsetUndoTaken = true;
                }

                // 累加"字段的增量"，而不是"字段全值"。
                var delta = newOffset - _lastAppliedOffset;

                if (delta != Vector3.zero)
                {
                    for (var i = 0; i < curve.points.Count; i++)
                    {
                        var p = curve.points[i];
                        p.position += delta;
                        curve.points[i] = p;
                    }

                    _offset = newOffset;
                    _lastAppliedOffset = newOffset;

                    curve.MarkDirty();
                    SceneView.RepaintAll();
                }
            }
        }

        // 松手 / 离开该控件后（hotControl 归 0），下一次交互重新计 Undo。
        if (GUIUtility.hotControl == 0)
            _offsetUndoTaken = false;

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Reset Offset"))
        {
            if (curve.points.Count > 0)
            {
                Undo.RecordObject(curve, "Reset Offset");

                // 把"已应用的偏移"反向加回去，曲线精确复位：
                var back = -_lastAppliedOffset;

                if (back != Vector3.zero)
                {
                    for (var i = 0; i < curve.points.Count; i++)
                    {
                        var p = curve.points[i];
                        p.position += back;
                        curve.points[i] = p;
                    }
                }

                _offset = Vector3.zero;
                _lastAppliedOffset = Vector3.zero;

                curve.MarkDirty();
                SceneView.RepaintAll();
            }
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // 快捷操作：
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Rebuild Tangents"))
            curve.RebuildTangents();

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Add Point"))
        {
            Undo.RecordObject(curve, "Add Point");

            var last = curve.points.Count > 0
                ? curve.points[^1].position + Vector3.right
                : Vector3.zero;

            curve.points.Add(new AniControlPoint(last));
            curve.MarkDirty();
            SceneView.RepaintAll();
        }

        if (GUILayout.Button("Clear"))
        {
            Undo.RecordObject(curve, "Clear");
            curve.points.Clear();
            curve.points.Add(new AniControlPoint(Vector3.zero));
            curve.points.Add(new AniControlPoint(Vector3.right * 5));
            selected = -1;
            curve.MarkDirty();
            SceneView.RepaintAll();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        EditorGUILayout.HelpBox("在 Scene 视图中：\n" +
                                "- 右键点击：添加下一个控制点\n" +
                                "- 左键拖动：移动控制点 / 切线\n" +
                                "- Q/W/E/R：切换 选择/添加/删除/整体\n" +
                                "- Delete：删除选中点\n" +
                                "- 整体模式下拖 PositionHandle 可平移全部点\n" +
                                "- Inspector 的 Offset 拖动即时生效，拖回 0 即还原\n" +
                                "- Alt：拖切线时吸附到更近轴\n" +
                                "- Alt+Shift：强制水平\n" +
                                "- Alt+Ctrl：强制垂直",
            MessageType.Info);

        serializedObject.ApplyModifiedProperties();
    }

    // ============================================================
    // Scene
    // ============================================================

    void OnSceneGUICb(SceneView sceneView)
    {
        if (curve == null || curve.points == null) return;

        if (Selection.activeObject != curve) return;

        var e = Event.current;

        HandleHotkeys(e);
        DrawCurve();

        switch (mode)
        {
            case EditMode.Select:
                DrawPointsAndTangents();
                if (showAddButtons) DrawAddButtons();
                break;

            case EditMode.Add:
                if (showAddButtons) DrawAddButtons();
                break;

            case EditMode.Delete:
                DrawDeleteButtons();
                break;

            case EditMode.MoveAll:
                DrawMoveAllHandle();
                break;
        }

        HandleAddPoint(e, sceneView);
    }

    // ============================================================
    // 画曲线
    // ============================================================

    void DrawCurve()
    {
        var samples = curve.GetSamples();

        Handles.color = curve.curveColor;

        if (samples.Length < 2) return;

        var thickness = Mathf.Max(1f, lineThickness);

        // 用粗线绘制：Handles.DrawAAPolyLine 支持宽度（以像素为单位）
        Handles.DrawAAPolyLine(thickness, samples);
    }

    // ============================================================
    // 画点 + 切线
    // ============================================================

    void DrawPointsAndTangents()
    {
        for (var i = 0; i < curve.points.Count; i++)
        {
            var p = curve.points[i];

            // 颜色：
            if (i == selected) Handles.color = Color.yellow;
            else if (i == 0) Handles.color = Color.green;
            else if (i == curve.points.Count - 1) Handles.color = Color.red;
            else Handles.color = curve.pointColor;

            // 画点：
            var size = HandleUtility.GetHandleSize(p.position) * PointSize;

            Handles.SphereHandleCap(0, p.position, Quaternion.identity, size, EventType.Repaint);

            // 左键点击 / 拖动：
            if (Event.current.type == EventType.MouseDown &&
                Event.current.button == 0 &&
                !Event.current.alt)
            {
                var dist = HandleUtility.DistanceToCircle(p.position, size);

                if (dist < 0.1f)
                {
                    selected = i;
                    dragging = i;

                    Repaint();
                    SceneView.RepaintAll();
                    Event.current.Use();
                }
            }
            else if (Event.current.type == EventType.MouseDrag &&
                     dragging == i)
            {
                var ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
                var plane = GetDragPlane(p.position);

                if (plane.Raycast(ray, out var d))
                {
                    var worldPos = ray.GetPoint(d);

                    Undo.RecordObject(curve, "Move Point");
                    p.position = worldPos;
                    curve.points[i] = p;
                    curve.MarkDirty();
                }

                Event.current.Use();
            }
            else if (Event.current.type == EventType.MouseUp &&
                     dragging == i)
            {
                dragging = -1;
                Event.current.Use();
            }

            // 序号：
            Handles.Label(p.position + Vector3.up * 0.3f, $"P{i}");

            // 切线：
            if (i == selected)
                DrawTangents(i);
        }
    }

    // ============================================================
    // 画切线（按模式联动 + Alt 吸附）
    // ============================================================

    void DrawTangents(int i)
    {
        var p = curve.points[i];

        // ---------------- 入切线 ----------------

        var inDraggable = IsDraggable(p.inMode);
        var inWorld = p.position + p.inTangent;

        Handles.color = inDraggable
            ? Color.blue
            : new Color(0.5f, 0.5f, 1f, 0.5f);

        Handles.DrawLine(p.position, inWorld);

        if (inDraggable)
        {
            EditorGUI.BeginChangeCheck();

            var newIn = Handles.FreeMoveHandle(inWorld,
                HandleUtility.GetHandleSize(inWorld) * TangentSize,
                Vector3.zero,
                Handles.SphereHandleCap);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(curve, "Move In Tangent");

                p.inTangent = Snap(newIn - p.position);

                ApplyTangentRelation(ref p, isIn: true);

                curve.points[i] = p;
                curve.MarkDirty();
                SceneView.RepaintAll();
            }
        }

        // ---------------- 出切线 ----------------

        var outDraggable = IsDraggable(p.outMode);
        var outWorld = p.position + p.outTangent;

        Handles.color = outDraggable
            ? Color.red
            : new Color(1f, 0.5f, 0.5f, 0.5f);

        Handles.DrawLine(p.position, outWorld);

        if (outDraggable)
        {
            EditorGUI.BeginChangeCheck();

            var newOut = Handles.FreeMoveHandle(outWorld,
                HandleUtility.GetHandleSize(outWorld) * TangentSize,
                Vector3.zero,
                Handles.SphereHandleCap);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(curve, "Move Out Tangent");

                p.outTangent = Snap(newOut - p.position);

                ApplyTangentRelation(ref p, isIn: false);

                curve.points[i] = p;
                curve.MarkDirty();
                SceneView.RepaintAll();
            }
        }
    }

    // 模式是否可拖：
    static bool IsDraggable(AniTangentMode mode)
    {
        return mode switch
        {
            AniTangentMode.Free => true,
            AniTangentMode.Mirrored => true,
            AniTangentMode.Continuous => true,
            AniTangentMode.Broken => true,
            _ => false, // Auto / Clamped / Linear / Constant / Flat / Fixed / Plateau
        };
    }

    // 拖一边，按「拖的那边的模式」联动另一边：
    static void ApplyTangentRelation(ref AniControlPoint p, bool isIn)
    {
        if (isIn)
        {
            switch (p.inMode)
            {
                case AniTangentMode.Mirrored:
                    p.outTangent = -p.inTangent;
                    break;

                case AniTangentMode.Continuous:
                    p.outTangent = -p.inTangent.normalized * p.outTangent.magnitude;
                    break;

                case AniTangentMode.Broken:
                case AniTangentMode.Free:
                    break;
            }
        }
        else
        {
            switch (p.outMode)
            {
                case AniTangentMode.Mirrored:
                    p.inTangent = -p.outTangent;
                    break;

                case AniTangentMode.Continuous:
                    p.inTangent = -p.outTangent.normalized * p.inTangent.magnitude;
                    break;

                case AniTangentMode.Broken:
                case AniTangentMode.Free:
                    break;
            }
        }
    }

    // ============================================================
    // 吸附 / 投影辅助
    // ============================================================

    /// <summary>
    /// 按住 Alt 时吸附：Alt 自动吸附更近轴，Alt+Shift 强制水平，Alt+Ctrl 强制垂直。
    /// 不按 Alt 原样返回。
    /// </summary>
    Vector3 Snap(Vector3 v)
    {
        if (!Event.current.alt) return v;

        if (Event.current.shift) return ZeroVertical(v);
        if (Event.current.control) return ZeroHorizontal(v);

        return SnapToNearestAxis(v);
    }

    // 吸附到更近的轴（按 _plane 比较两个平面内轴）
    Vector3 SnapToNearestAxis(Vector3 v)
    {
        switch (_plane)
        {
            case EditPlane.XY:
                return Mathf.Abs(v.x) >= Mathf.Abs(v.y)
                    ? new Vector3(v.x, 0f, v.z)
                    : new Vector3(0f, v.y, v.z);

            case EditPlane.XZ:
                return Mathf.Abs(v.x) >= Mathf.Abs(v.z)
                    ? new Vector3(v.x, v.y, 0f)
                    : new Vector3(0f, v.y, v.z);

            case EditPlane.YZ:
                return Mathf.Abs(v.y) >= Mathf.Abs(v.z)
                    ? new Vector3(v.x, v.y, 0f)
                    : new Vector3(v.x, 0f, v.z);

            default:
                return v;
        }
    }

    // 强制水平：归零“垂直轴”，保留水平轴和第三轴
    // XY：水平 X，垂直 Y；XZ：水平 X，垂直 Z；YZ：水平 Y，垂直 Z
    Vector3 ZeroVertical(Vector3 v)
    {
        switch (_plane)
        {
            case EditPlane.XY: return new Vector3(v.x, 0f, v.z);
            case EditPlane.XZ: return new Vector3(v.x, v.y, 0f);
            case EditPlane.YZ: return new Vector3(v.x, v.y, 0f);
            default: return v;
        }
    }

    // 强制垂直：归零“水平轴”，保留垂直轴和第三轴
    // XY：垂直 Y；XZ：垂直 Z；YZ：垂直 Z
    Vector3 ZeroHorizontal(Vector3 v)
    {
        switch (_plane)
        {
            case EditPlane.XY: return new Vector3(0f, v.y, v.z);
            case EditPlane.XZ: return new Vector3(0f, v.y, v.z);
            case EditPlane.YZ: return new Vector3(v.x, 0f, v.z);
            default: return v;
        }
    }

    // 按编辑平面构造拖动投影平面
    Plane GetEditPlane(Vector3 pivot)
    {
        switch (_plane)
        {
            case EditPlane.XY: return new Plane(Vector3.forward, pivot);
            case EditPlane.XZ: return new Plane(Vector3.up, pivot);
            case EditPlane.YZ: return new Plane(Vector3.right, pivot);
            default: return new Plane(Vector3.forward, pivot);
        }
    }

    // 统一取“拖动投影平面”：开关开用编辑平面，否则用相机平面
    Plane GetDragPlane(Vector3 pivot)
    {
        if (_projectToEditPlane) return GetEditPlane(pivot);

        var camNormal = SceneView.currentDrawingSceneView != null
            ? SceneView.currentDrawingSceneView.camera.transform.forward
            : Vector3.forward;

        return new Plane(camNormal, pivot);
    }

    // ============================================================
    // 整体位移（Scene 视图 PositionHandle）
    // ============================================================

    void DrawMoveAllHandle()
    {
        if (curve.points.Count == 0) return;

        // 以所有点的中心作为手柄位置：
        var center = Vector3.zero;

        foreach (var p in curve.points)
            center += p.position;

        center /= curve.points.Count;

        Handles.color = Color.cyan;

        EditorGUI.BeginChangeCheck();

        var newCenter = Handles.PositionHandle(center, Quaternion.identity);

        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(curve, "Move All Points");

            var delta = newCenter - center;

            for (var i = 0; i < curve.points.Count; i++)
            {
                var p = curve.points[i];
                p.position += delta;
                curve.points[i] = p;
            }

            curve.MarkDirty();
            SceneView.RepaintAll();
        }
    }

    // ============================================================
    // 中点加按钮
    // ============================================================

    void DrawAddButtons()
    {
        if (!showAddButtons) return;

        Handles.color = Color.green;

        var size = (mode == EditMode.Add) ? AddBtnSize * 1.5f : AddBtnSize;

        for (var i = 0; i < curve.points.Count - 1; i++)
        {
            var mid = (curve.points[i].position + curve.points[i + 1].position) * 0.5f;

            if (Handles.Button(mid, Quaternion.identity, size, size, Handles.DotHandleCap))
                AddPointBetween(i, i + 1);
        }

        if (curve.closed && curve.points.Count >= 2)
        {
            var mid = (curve.points[0].position + curve.points[^1].position) * 0.5f;

            if (Handles.Button(mid, Quaternion.identity, size, size, Handles.DotHandleCap))
                AddPointBetween(curve.points.Count - 1, 0);
        }
    }

    void AddPointBetween(int i1, int i2)
    {
        Undo.RecordObject(curve, "Add Point");

        var pos = (curve.points[i1].position + curve.points[i2].position) * 0.5f;

        var insertIndex = (i1 < i2) ? i1 + 1 : curve.points.Count;

        curve.points.Insert(insertIndex, new AniControlPoint(pos));

        selected = insertIndex;
        curve.MarkDirty();
        SceneView.RepaintAll();
    }

    // ============================================================
    // 删除按钮
    // ============================================================

    void DrawDeleteButtons()
    {
        if (curve.points.Count <= 2) return;

        Handles.color = Color.red;

        for (var i = 0; i < curve.points.Count; i++)
        {
            if (Handles.Button(curve.points[i].position, Quaternion.identity,
                    DelBtnSize, DelBtnSize, Handles.SphereHandleCap))
            {
                Undo.RecordObject(curve, "Delete Point");
                curve.points.RemoveAt(i);

                if (selected == i) selected = -1;
                else if (selected > i) selected--;

                curve.MarkDirty();
                SceneView.RepaintAll();
                return;
            }
        }
    }

    // ============================================================
    // 右键加点
    // ============================================================

    void HandleAddPoint(Event e, SceneView sceneView)
    {
        if (e.type != EventType.MouseDown) return;
        if (e.button != 1) return;

        var ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

        var pivot = curve.points.Count > 0
            ? curve.points[^1].position
            : Vector3.zero;

        var plane = GetDragPlane(pivot);

        if (plane.Raycast(ray, out var dist))
        {
            var worldPos = ray.GetPoint(dist);

            Undo.RecordObject(curve, "Add Control Point");
            curve.points.Add(new AniControlPoint(worldPos, 0.5f));
            curve.MarkDirty();

            e.Use();
            SceneView.RepaintAll();
        }
    }

    // ============================================================
    // 快捷键
    // ============================================================

    void HandleHotkeys(Event e)
    {
        if (e.type != EventType.KeyDown) return;

        switch (e.keyCode)
        {
            case KeyCode.Q:
                mode = EditMode.Select;
                e.Use();
                SceneView.RepaintAll();
                break;

            case KeyCode.W:
                mode = EditMode.Add;
                e.Use();
                SceneView.RepaintAll();
                break;

            case KeyCode.E:
                mode = EditMode.Delete;
                e.Use();
                SceneView.RepaintAll();
                break;

            case KeyCode.R:
                mode = EditMode.MoveAll;
                e.Use();
                SceneView.RepaintAll();
                break;

            case KeyCode.Delete:
            case KeyCode.Backspace:
                if (selected >= 0 && curve.points.Count > 2)
                {
                    Undo.RecordObject(curve, "Delete Point");
                    curve.points.RemoveAt(selected);
                    selected = -1;
                    curve.MarkDirty();
                    e.Use();
                    SceneView.RepaintAll();
                }

                break;
        }
    }
}
#endif