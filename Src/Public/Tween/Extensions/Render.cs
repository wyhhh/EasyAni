using UnityEngine;
using UnityEngine.UI;
#if EASYANI_TMP
using TMPro;
#endif

namespace EasyAniLib
{
    // 所谓Tween的Extensions，就是用已有的API封装上层的各种功能，虽然没有针对性的优化
    // 但胜在方便，可以快速封装以支持功能，而且也足够了，因为这种一般用的很少：
    partial struct Ani
    {
#region GradientColor

        /// <summary>
        /// 按 <see cref="Gradient.Evaluate"/> 采样，把颜色写到 Image。
        /// 内部是一个 Custom01：t 从 0 到 1，颜色 = gradient.Evaluate(t)。
        /// </summary>
        public Ani GradientColor(Image img, Gradient gradient)
            => cantCompile ? LogCantCompile(nameof(GradientColor)) : GradientColorAndSet(img, gradient);

        /// <summary>按 Gradient 采样写 SpriteRenderer.color。</summary>
        public Ani GradientColor(SpriteRenderer sr, Gradient gradient)
            => cantCompile ? LogCantCompile(nameof(GradientColor)) : GradientColorAndSet(sr, gradient);

        /// <summary>按 Gradient 采样写 Light.color。</summary>
        public Ani GradientColor(Light light, Gradient gradient)
            => cantCompile ? LogCantCompile(nameof(GradientColor)) : GradientColorAndSet(light, gradient);

        /// <summary>按 Gradient 采样写 Camera.backgroundColor。</summary>
        public Ani GradientColor(Camera camera, Gradient gradient)
            => cantCompile ? LogCantCompile(nameof(GradientColor)) : GradientColorAndSet(camera, gradient);

        /// <summary>按 Gradient 采样写 Shadow.effectColor。</summary>
        public Ani GradientColor(Shadow shadow, Gradient gradient)
            => cantCompile ? LogCantCompile(nameof(GradientColor)) : GradientColorAndSet(shadow, gradient);

        /// <summary>按 Gradient 采样写 Graphic.color。</summary>
        public Ani GradientColor(Graphic graphic, Gradient gradient)
            => cantCompile ? LogCantCompile(nameof(GradientColor)) : GradientColorAndSet(graphic, gradient);

        /// <summary>按 Gradient 采样写 TextMesh.color。</summary>
        public Ani GradientColor(TextMesh textMesh, Gradient gradient)
            => cantCompile ? LogCantCompile(nameof(GradientColor)) : GradientColorAndSet(textMesh, gradient);

        /// <summary>按 Gradient 采样写 Material.color。</summary>
        public Ani GradientColor(Material mat, Gradient gradient)
            => cantCompile ? LogCantCompile(nameof(GradientColor)) : GradientColorAndSet(mat, gradient);

        /// <summary>
        /// 底层实现：<see cref="Custom"/>
        /// Material 的指定颜色属性沿 Gradient 走一遍：按 t 采样 gradient 写入属性色。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        /// <param name="property">颜色属性名。</param>
        /// <param name="gradient">颜色渐变。</param>
        public Ani GradientColor(Material mat, string property, Gradient gradient)
            => cantCompile ? LogCantCompile(nameof(GradientColor)) : GradientColorAndSet(mat, property, gradient);

#endregion

#region BlendColor

        /// <summary>
        /// 叠加式颜色偏移：把 <paramref name="target"/> 与当前颜色之差按增量累加到颜色上。
        /// 多个 BlendColor 可以叠加到同一目标，不会互相覆盖（对比 Color / ColorTo）。
        /// 底层实现是 <see cref="Custom"/>。
        /// </summary>
        /// <param name="img">目标 Image。</param>
        /// <param name="target">目标颜色。</param>
        /// <param name="ResetOnStage"> /// Loop 每轮开始时是否重新计算 delta（以本轮开始时的真实颜色为基准）。</param>
        public Ani BlendColor(Image img, Color target, bool ResetOnStage = false)
            => cantCompile ? LogCantCompile(nameof(BlendColor)) : BlendColorAndSet(img, target, ResetOnStage);

        public Ani BlendColor(SpriteRenderer sr, Color target, bool ResetOnStage = false)
            => cantCompile ? LogCantCompile(nameof(BlendColor)) : BlendColorAndSet(sr, target, ResetOnStage);

        public Ani BlendColor(Light light, Color target, bool ResetOnStage = false)
            => cantCompile ? LogCantCompile(nameof(BlendColor)) : BlendColorAndSet(light, target, ResetOnStage);

        public Ani BlendColor(Camera camera, Color target, bool ResetOnStage = false)
            => cantCompile ? LogCantCompile(nameof(BlendColor)) : BlendColorAndSet(camera, target, ResetOnStage);

        public Ani BlendColor(Shadow shadow, Color target, bool ResetOnStage = false)
            => cantCompile ? LogCantCompile(nameof(BlendColor)) : BlendColorAndSet(shadow, target, ResetOnStage);

        public Ani BlendColor(Graphic graphic, Color target, bool ResetOnStage = false)
            => cantCompile ? LogCantCompile(nameof(BlendColor)) : BlendColorAndSet(graphic, target, ResetOnStage);

        public Ani BlendColor(TextMesh textMesh, Color target, bool ResetOnStage = false)
            => cantCompile ? LogCantCompile(nameof(BlendColor)) : BlendColorAndSet(textMesh, target, ResetOnStage);

        public Ani BlendColor(Material mat, Color target, bool ResetOnStage = false)
            => cantCompile ? LogCantCompile(nameof(BlendColor)) : BlendColorAndSet(mat, target, ResetOnStage);

        /// <summary>
        /// 底层实现：<see cref="Custom"/>
        /// Material 的指定颜色属性叠加式偏移：把 <paramref name="target"/> 与当前属性色之差按增量累加到属性色上。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        /// <param name="property">颜色属性名。</param>
        /// <param name="target">目标颜色。</param>
        /// <param name="ResetOnStage">Loop 每轮开始时是否重新计算 delta。默认 true。</param>
        public Ani BlendColor(Material mat, string property, Color target, bool ResetOnStage = true)
            => cantCompile ? LogCantCompile(nameof(BlendColor)) : BlendColorAndSet(mat, property, target, ResetOnStage);

#endregion

#region Render

        /// <summary>
        /// 把 <paramref name="text"/> 的 <see cref="Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。
        /// </summary>
        public Ani FontSize(Text text, int from, int to)
            => cantCompile ? LogCantCompile(nameof(FontSize)) : FontSizeAndSet(text, from, to);

#if EASYANI_TMP
        /// <summary>
        /// 把 <paramref name="tmp"/> 的 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。
        /// 支持 <see cref="TextMeshProUGUI"/> 和 <see cref="TextMeshPro"/>。
        /// </summary>
        public Ani FontSize(TMP_Text tmp, int from, int to)
            => cantCompile ? LogCantCompile(nameof(FontSize)) : FontSizeAndSet(tmp, from, to);

        /// <summary>
        /// 把 <paramref name="tmp"/> 的 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>（float 版，支持亚像素）。
        /// </summary>
        public Ani FontSize(TMP_Text tmp, float from, float to)
            => cantCompile ? LogCantCompile(nameof(FontSize)) : FontSizeAndSet(tmp, from, to);

#endif

        /// <summary>
        /// 叠加式位移偏移：把 <paramref name="offset"/> 按进度增量累加到目标位置。
        /// 多个 BlendMove 可以叠加到同一目标，不会互相覆盖（对比 Move / MoveBy）。
        /// <para/>
        /// <paramref name="target"/> 支持 <see cref="Transform"/> 和 <see cref="RectTransform"/>（走 <c>anchoredPosition</c>）。
        /// <b>不支持</b> <see cref="Rigidbody"/> / <see cref="Rigidbody2D"/>：物理移动接受的是目标位置而非增量，多实例叠加语义不成立。
        /// </summary>
        /// <param name="offset">位移偏移量（相对量，不是目标位置）。</param>
        /// <param name="ResetOnStage">Loop 每轮开始时是否重置增量基准 <c>last</c>。默认 <c>true</c>。</param>
        /// <param name="local">是否使用 <c>localPosition</c>。默认 <c>false</c>（世界坐标）。仅对非 RectTransform 生效。</param>
        /// <param name="target">目标组件：<see cref="Transform"/> 或 <see cref="RectTransform"/>。默认用当前 Ani 的 Transform。</param>
        public Ani BlendMove(Vector3 offset, bool ResetOnStage = true, bool local = false, object target = null)
            => cantCompile ? LogCantCompile(nameof(BlendMove)) : BlendMoveAndSet(offset, ResetOnStage, local, target);

        /// <summary>叠加式位移偏移（xyz 分量版）。</summary>
        public Ani BlendMove(float x = 0, float y = 0, float z = 0, bool ResetOnStage = true, bool local = false, object target = null)
            => BlendMove(new Vector3(x, y, z), ResetOnStage, local, target);

        /// <summary>
        /// 叠加式缩放：把 <paramref name="scale"/> 作为倍率，按进度增量乘到 <c>localScale</c> 上。
        /// 多个 BlendScale 可以叠加到同一目标，最终为各倍率的乘积。
        /// <para/>
        /// <b>只作用于 <c>localScale</c></b>：<c>lossyScale</c> 是只读属性，无法直接叠加世界缩放。
        /// </summary>
        /// <param name="scale">缩放倍率。<c>1</c> 表示不变，<c>2</c> 放大两倍，<c>0.5</c> 缩小一半。</param>
        /// <param name="ResetOnStage">Loop 每轮开始时是否重置倍率基准 <c>last</c>。默认 <c>true</c>。</param>
        /// <param name="target">目标组件：<see cref="Transform"/>。默认用当前 Ani 的 Transform。</param>
        public Ani BlendScale(Vector3 scale, bool ResetOnStage = true, object target = null)
            => cantCompile ? LogCantCompile(nameof(BlendScale)) : BlendScaleAndSet(scale, ResetOnStage, target);

        /// <summary>叠加式缩放（xyz 分量版）。</summary>
        public Ani BlendScale(float x = 1, float y = 1, float z = 1, bool ResetOnStage = true, object target = null)
            => BlendScale(new Vector3(x, y, z), ResetOnStage, target);

        /// <summary>
        /// 叠加式旋转：把 <paramref name="delta"/> 作为旋转增量，按进度乘到目标旋转上。
        /// 多个 BlendRotate 可以叠加到同一目标，最终为各旋转增量的四元数乘积。
        /// </summary>
        /// <param name="delta">旋转增量（相对量，不是目标旋转）。</param>
        /// <param name="ResetOnStage">Loop 每轮开始时是否重置增量基准 <c>last</c>。默认 <c>true</c>。</param>
        /// <param name="local">是否读写 <c>localRotation</c>。默认 <c>false</c>（世界旋转 <c>rotation</c>）。</param>
        /// <param name="space">旋转坐标系。<c>Space.Self</c> 右乘（本地轴），<c>Space.World</c> 左乘（世界轴）。默认 <c>Space.Self</c>。</param>
        /// <param name="target">目标组件：<see cref="Transform"/>。默认用当前 Ani 的 Transform。</param>
        public Ani BlendRotate(Quaternion delta, bool ResetOnStage = true, bool local = false, Space space = UnityEngine.Space.Self, object target = null)
            => cantCompile ? LogCantCompile(nameof(BlendRotate)) : BlendRotateAndSet(delta, ResetOnStage, local, space, target);

        /// <summary>叠加式旋转（欧拉角增量版）。</summary>
        public Ani BlendRotate(Vector3 eulerDelta, bool ResetOnStage = true, bool local = false, Space space = UnityEngine.Space.Self, object target = null)
            => BlendRotate(Quaternion.Euler(eulerDelta), ResetOnStage, local, space, target);

        /// <summary>叠加式旋转（xyz 欧拉角分量版）。</summary>
        public Ani BlendRotate(float x = 0, float y = 0, float z = 0, bool ResetOnStage = true, bool local = false, Space space = UnityEngine.Space.Self, object target = null)
            => BlendRotate(Quaternion.Euler(x, y, z), ResetOnStage, local, space, target);

        /// <summary>
        /// RectTransform 的 anchoredPosition 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// </summary>
        /// <param name="rts">目标 RectTransform。</param>
        /// <param name="from">起始 anchoredPosition。</param>
        /// <param name="to">目标 anchoredPosition。</param>
        public Ani Move(RectTransform rts, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(Move)) : MoveAndSet(rts, from, to);

        /// <summary>
        /// 底层实现：<see cref="CustomFloat(float, float)"/>
        /// 支持 Scrollbar 的 Value 插值。
        /// </summary>
        /// <param name="scrollbar">目标 Scrollbar。</param>
        /// <param name="from">起始 Value。</param>
        /// <param name="to">目标 Value。</param>
        public Ani Value(Scrollbar scrollbar, float from, float to) => cantCompile ? LogCantCompile(nameof(Value)) : ValueAndSet(scrollbar, from, to);

        /// <summary>
        /// 底层实现：<see cref="CustomFloat(float, float)"/>
        /// 支持 Slider 的 Value 插值。
        /// </summary>
        /// <param name="slider">目标 Slider。</param>
        /// <param name="from">起始 Value。</param>
        /// <param name="to">目标 Value。</param>
        public Ani Value(Slider slider, float from, float to) => cantCompile ? LogCantCompile(nameof(Value)) : ValueAndSet(slider, from, to);

        /// <summary>
        /// Image 的 fillAmount 从 from 过渡到 to（0~1）。
        /// 只对 <c>Image.type == Filled</c> 生效。
        /// </summary>
        public Ani FillAmount(Image img, float from, float to)
            => cantCompile ? LogCantCompile(nameof(FillAmount)) : FillAmountAndSet(img, from, to);

        /// <summary>
        /// LayoutElement 的 flexibleWidth / flexibleHeight 从 from 过渡到 to。
        /// </summary>
        public Ani FlexibleSize(LayoutElement le, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(FlexibleSize)) : FlexibleSizeAndSet(le, from, to);

        /// <summary>LayoutElement 的 minWidth / minHeight 从 from 过渡到 to。</summary>
        public Ani MinSize(LayoutElement le, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(MinSize)) : MinSizeAndSet(le, from, to);

        /// <summary>LayoutElement 的 preferredWidth / preferredHeight 从 from 过渡到 to。</summary>
        public Ani PreferredSize(LayoutElement le, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(PreferredSize)) : PreferredSizeAndSet(le, from, to);

        /// <summary>Shadow / Outline 的 effectDistance 从 from 过渡到 to。</summary>
        public Ani EffectDistance(Shadow shadow, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(EffectDistance)) : EffectDistanceAndSet(shadow, from, to);

        /// <summary>RectTransform 的 anchoredPosition 从 from 过渡到 to。</summary>
        public Ani AnchorPos(RectTransform rts, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(AnchorPos)) : AnchorPosAndSet(rts, from, to);

        /// <summary>RectTransform 的 anchoredPosition3D 从 from 过渡到 to。</summary>
        public Ani AnchorPos3D(RectTransform rts, Vector3 from, Vector3 to)
            => cantCompile ? LogCantCompile(nameof(AnchorPos3D)) : AnchorPos3DAndSet(rts, from, to);

        /// <summary>RectTransform 的 sizeDelta 从 from 过渡到 to。</summary>
        public Ani SizeDelta(RectTransform rts, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(SizeDelta)) : SizeDeltaAndSet(rts, from, to);

        /// <summary>RectTransform 的 anchorMin 从 from 过渡到 to。</summary>
        public Ani AnchorMin(RectTransform rts, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(AnchorMin)) : AnchorMinAndSet(rts, from, to);

        /// <summary>RectTransform 的 anchorMax 从 from 过渡到 to。</summary>
        public Ani AnchorMax(RectTransform rts, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(AnchorMax)) : AnchorMaxAndSet(rts, from, to);

        /// <summary>RectTransform 的 pivot 从 from 过渡到 to。</summary>
        public Ani Pivot(RectTransform rts, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(Pivot)) : PivotAndSet(rts, from, to);

        /// <summary>RectTransform 的 offsetMin 从 from 过渡到 to。</summary>
        public Ani OffsetMin(RectTransform rts, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(OffsetMin)) : OffsetMinAndSet(rts, from, to);

        /// <summary>RectTransform 的 offsetMax 从 from 过渡到 to。</summary>
        public Ani OffsetMax(RectTransform rts, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(OffsetMax)) : OffsetMaxAndSet(rts, from, to);

        /// <summary>
        /// ScrollRect 的 horizontalNormalizedPosition / verticalNormalizedPosition 插值。
        /// 两个分量都在 [0,1] 范围内，同时 Lerp。
        /// </summary>
        /// <param name="scroll">目标 ScrollRect。</param>
        /// <param name="from">起始归一化位置。</param>
        /// <param name="to">目标归一化位置。</param>
        public Ani NormalizedPos(ScrollRect scroll, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(NormalizedPos)) : NormalizedPosAndSet(scroll, from, to).Snap();

        /// <summary>
        /// Material 的纹理偏移（texture offset）插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// <para/>
        /// property 用 <see cref="Shader.PropertyToID"/> 获取，避免字符串哈希开销。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        /// <param name="property">纹理属性 ID（如 <c>Shader.PropertyToID("_MainTex")</c>）。</param>
        /// <param name="from">起始 offset。</param>
        /// <param name="to">目标 offset。</param>
        public Ani Offset(Material mat, string property, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(Offset)) : OffsetAndSet(mat, property, from, to);

        /// <summary>
        /// Material 的纹理缩放（texture tiling）插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        /// <param name="property">纹理属性 ID。</param>
        /// <param name="from">起始 tiling。</param>
        /// <param name="to">目标 tiling。</param>
        public Ani Tiling(Material mat, string property, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(Tiling)) : TilingAndSet(mat, property, from, to);

        /// <summary>
        /// 底层实现：<see cref="CustomColor"/>
        /// Material 的指定颜色属性插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        /// <param name="property">颜色属性名（如 "_Color" / "_TintColor" / "_EmissionColor"）。</param>
        /// <param name="from">起始颜色。</param>
        /// <param name="to">目标颜色。</param>
        public Ani Color(Material mat, string property, Color from, Color to)
            => cantCompile ? LogCantCompile(nameof(Color)) : ColorAndSet(mat, property, from, to);

        /// <summary>
        /// Material 的指定 float 属性插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// <para/>
        /// property 用 <see cref="Shader.PropertyToID"/> 转 int，运行期零哈希。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        /// <param name="property">float 属性名（如 "_Metallic" / "_Glossiness" / "_Cutoff"）。</param>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        public Ani Float(Material mat, string property, float from, float to)
            => cantCompile ? LogCantCompile(nameof(Float)) : FloatAndSet(mat, property, from, to);

        /// <summary>
        /// Material 的主纹理偏移（<c>mainTextureOffset</c>）插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// <para/>
        /// 固定 <c>_MainTex</c>。如需指定其它纹理属性，用 <see cref="Offset(Material, string, Vector2, Vector2)"/>。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        /// <param name="from">起始 offset。</param>
        /// <param name="to">目标 offset。</param>
        public Ani MainTextureOffset(Material mat, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(MainTextureOffset)) : MainTextureOffsetAndSet(mat, from, to);

        /// <summary>
        /// Material 的主纹理缩放（<c>mainTextureScale</c>）插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// <para/>
        /// 固定 <c>_MainTex</c>。如需指定其它纹理属性，用 <see cref="Tiling(Material, string, Vector2, Vector2)"/>。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        /// <param name="from">起始 tiling。</param>
        /// <param name="to">目标 tiling。</param>
        public Ani MainTextureScale(Material mat, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(MainTextureScale)) : MainTextureScaleAndSet(mat, from, to);

        /// <summary>
        /// Material 的指定 Vector4 属性插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// <para/>
        /// property 用 <see cref="Shader.PropertyToID"/> 转 int，运行期零哈希。
        /// </summary>
        /// <param name="mat">目标 Material。</param>
        /// <param name="property">Vector4 属性名（如 "_MainTex_ST" / "_Color" 的 Vector 视图）。</param>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        public Ani Vector(Material mat, string property, Vector4 from, Vector4 to)
            => cantCompile ? LogCantCompile(nameof(Vector)) : VectorAndSet(mat, property, from, to);

        /// <summary>
        /// Light 的 intensity 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// </summary>
        /// <param name="light">目标 Light。</param>
        /// <param name="from">起始强度。</param>
        /// <param name="to">目标强度。</param>
        public Ani Intensity(Light light, float from, float to)
            => cantCompile ? LogCantCompile(nameof(Intensity)) : IntensityAndSet(light, from, to);

        /// <summary>
        /// Light 的 shadowStrength 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// </summary>
        /// <param name="light">目标 Light。</param>
        /// <param name="from">起始阴影强度。</param>
        /// <param name="to">目标阴影强度。</param>
        public Ani ShadowStrength(Light light, float from, float to)
            => cantCompile ? LogCantCompile(nameof(ShadowStrength)) : ShadowStrengthAndSet(light, from, to);

        /// <summary>
        /// LineRenderer 的颜色对插值：从 <paramref name="from"/> 到 <paramref name="to"/>，同时更新 startColor / endColor。
        /// </summary>
        /// <param name="lr">目标 LineRenderer。</param>
        /// <param name="from">起始颜色对。</param>
        /// <param name="to">目标颜色对。</param>
        public Ani Color2(LineRenderer lr, Color2 from, Color2 to)
            => cantCompile ? LogCantCompile(nameof(Color2)) : Color2AndSet(lr, from, to);

        /// <summary>
        /// TrailRenderer 的 startWidth / endWidth 一起插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// <para/>
        /// 用 <c>Vector2(x, y)</c> 同时表示 startWidth / endWidth。
        /// </summary>
        /// <param name="tr">目标 TrailRenderer。</param>
        /// <param name="from">起始尺寸 (startWidth, endWidth)。</param>
        /// <param name="to">目标尺寸 (startWidth, endWidth)。</param>
        public Ani Resize(TrailRenderer tr, Vector2 from, Vector2 to)
            => cantCompile ? LogCantCompile(nameof(Resize)) : ResizeAndSet(tr, from, to);

        /// <summary>
        /// TrailRenderer 的 time 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// </summary>
        /// <param name="tr">目标 TrailRenderer。</param>
        /// <param name="from">起始 time。</param>
        /// <param name="to">目标 time。</param>
        public Ani Time(TrailRenderer tr, float from, float to)
            => cantCompile ? LogCantCompile(nameof(Time)) : TimeAndSet(tr, from, to);

#endregion

#region Camera

        /// <summary>
        /// Camera 的 <c>aspect</c> 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// 默认更新是 LateUpdate 中。
        /// </summary>
        /// <param name="camera">目标 Camera。</param>
        /// <param name="from">起始 aspect。</param>
        /// <param name="to">目标 aspect。</param>
        public Ani Aspect(Camera camera, float from, float to)
            => cantCompile ? LogCantCompile(nameof(Aspect)) : AspectAndSet(camera, from, to);

        /// <summary>
        /// Camera 的 orthographicSize 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// 默认更新是 LateUpdate 中。
        /// </summary>
        /// <param name="camera">目标 Camera。</param>
        /// <param name="from">起始正交尺寸。</param>
        /// <param name="to">目标正交尺寸。</param>
        public Ani OrthoSize(Camera camera, float from, float to)
            => cantCompile ? LogCantCompile(nameof(OrthoSize)) : OrthoSizeAndSet(camera, from, to);

        /// <summary>
        /// Camera 的 fieldOfView 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// 默认更新是 LateUpdate 中。
        /// <para/>
        /// 合法范围 [1, 179]。越界会打印警告，但不阻止（用户自行保证）。
        /// </summary>
        /// <param name="camera">目标 Camera。</param>
        /// <param name="from">起始 FOV（度）。</param>
        /// <param name="to">目标 FOV（度）。</param>
        public Ani FieldOfView(Camera camera, float from, float to)
            => cantCompile ? LogCantCompile(nameof(FieldOfView)) : FieldOfViewAndSet(camera, from, to);

        /// <summary>
        /// Camera 的 nearClipPlane 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// 默认更新是 LateUpdate 中。
        /// <para/>
        /// 必须大于 0。非正数会打印警告，但不阻止。
        /// </summary>
        /// <param name="camera">目标 Camera。</param>
        /// <param name="from">起始近裁剪面。</param>
        /// <param name="to">目标近裁剪面。</param>
        public Ani NearClipPlane(Camera camera, float from, float to)
            => cantCompile ? LogCantCompile(nameof(NearClipPlane)) : NearClipPlaneAndSet(camera, from, to);

        /// <summary>
        /// Camera 的 farClipPlane 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// 默认更新是 LateUpdate 中。
        /// <para/>
        /// 必须大于 nearClipPlane。越界会打印警告，但不阻止。
        /// </summary>
        /// <param name="camera">目标 Camera。</param>
        /// <param name="from">起始远裁剪面。</param>
        /// <param name="to">目标远裁剪面。</param>
        public Ani FarClipPlane(Camera camera, float from, float to)
            => cantCompile ? LogCantCompile(nameof(FarClipPlane)) : FarClipPlaneAndSet(camera, from, to);

        /// <summary>
        /// Camera 的 rect 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// 默认更新是 LateUpdate 中。
        /// </summary>
        /// <param name="camera">目标 Camera。</param>
        /// <param name="from">起始视口矩形。</param>
        /// <param name="to">目标视口矩形。</param>
        public Ani Rect(Camera camera, Rect from, Rect to)
            => cantCompile ? LogCantCompile(nameof(Rect)) : RectAndSet(camera, from, to);

        /// <summary>
        /// Camera 的 pixelRect 插值：从 <paramref name="from"/> 到 <paramref name="to"/>。
        /// 默认更新是 LateUpdate 中。
        /// </summary>
        /// <param name="camera">目标 Camera。</param>
        /// <param name="from">起始像素矩形。</param>
        /// <param name="to">目标像素矩形。</param>
        public Ani PixelRect(Camera camera, Rect from, Rect to)
            => cantCompile ? LogCantCompile(nameof(PixelRect)) : PixelRectAndSet(camera, from, to);

#endregion

#region Animator

        /// <summary>
        /// 对 Animator 的 speed 属性进行 from/to 插值：
        /// </summary>
        public Ani AnimatorSpeed(Animator anim, float from, float to)
            => cantCompile ? LogCantCompile(nameof(AnimatorSpeed)) : AnimatorSpeedAndSet(anim, from, to);

#endregion
    }

    partial class Tween
    {
#region GradientColor

        /// <summary>自动播放：Image 的 Tween 按 Gradient 采样颜色。</summary>
        public static Ani DOGradientColor(this Image img, Gradient gradient, float time = 1)
            => Ani.TweenSet(time, img.gameObject).GradientColor(img, gradient).PlayTweenLike();

        /// <summary>自动播放：SpriteRenderer 的 Tween 按 Gradient 采样颜色。</summary>
        public static Ani DOGradientColor(this SpriteRenderer sr, Gradient gradient, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).GradientColor(sr, gradient).PlayTweenLike();

        /// <summary>自动播放：Light 的 Tween 按 Gradient 采样颜色。</summary>
        public static Ani DOGradientColor(this Light light, Gradient gradient, float time = 1)
            => Ani.TweenSet(time, light.gameObject).GradientColor(light, gradient).PlayTweenLike();

        /// <summary>自动播放：Camera 的 Tween 按 Gradient 采样颜色。</summary>
        public static Ani DOGradientColor(this Camera camera, Gradient gradient, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).GradientColor(camera, gradient).PlayTweenLike();

        /// <summary>自动播放：Shadow 的 Tween 按 Gradient 采样颜色。</summary>
        public static Ani DOGradientColor(this Shadow shadow, Gradient gradient, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).GradientColor(shadow, gradient).PlayTweenLike();

        /// <summary>自动播放：Graphic 的 Tween 按 Gradient 采样颜色。</summary>
        public static Ani DOGradientColor(this Graphic graphic, Gradient gradient, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).GradientColor(graphic, gradient).PlayTweenLike();

        /// <summary>自动播放：TextMesh 的 Tween 按 Gradient 采样颜色。</summary>
        public static Ani DOGradientColor(this TextMesh textMesh, Gradient gradient, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).GradientColor(textMesh, gradient).PlayTweenLike();

        /// <summary>自动播放：Material 的 Tween 按 Gradient 采样颜色。</summary>
        public static Ani DOGradientColor(this Material mat, Gradient gradient, float time = 1)
            => Ani.TweenSet(time).GradientColor(mat, gradient).PlayTweenLike();

        /// <summary>自动播放：Material 的指定颜色属性沿 Gradient 走一遍。</summary>
        public static Ani DOGradientColor(this Material mat, string property, Gradient gradient, float time = 1)
            => Ani.TweenSet(time).GradientColor(mat, property, gradient).PlayTweenLike();

#endregion

#region BlendColor

// Image
        /// <summary>自动播放：Image 的 Tween 叠加式颜色偏移。</summary>
        public static Ani DOBlendColor(this Image img, Color target, bool ResetOnStage = false, float time = 1)
            => Ani.TweenSet(time, img.gameObject).BlendColor(img, target, ResetOnStage).PlayTweenLike();

// SpriteRenderer
        /// <summary>自动播放：SpriteRenderer 的 Tween 叠加式颜色偏移。</summary>
        public static Ani DOBlendColor(this SpriteRenderer sr, Color target, bool ResetOnStage = false, float time = 1)
            => Ani.TweenSet(time, sr.gameObject).BlendColor(sr, target, ResetOnStage).PlayTweenLike();

// Light
        /// <summary>自动播放：Light 的 Tween 叠加式颜色偏移。</summary>
        public static Ani DOBlendColor(this Light light, Color target, bool ResetOnStage = false, float time = 1)
            => Ani.TweenSet(time, light.gameObject).BlendColor(light, target, ResetOnStage).PlayTweenLike();

// Camera
        /// <summary>自动播放：Camera 的 Tween 叠加式颜色偏移。</summary>
        public static Ani DOBlendColor(this Camera camera, Color target, bool ResetOnStage = false, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).BlendColor(camera, target, ResetOnStage).PlayTweenLike();

// Shadow
        /// <summary>自动播放：Shadow 的 Tween 叠加式颜色偏移。</summary>
        public static Ani DOBlendColor(this Shadow shadow, Color target, bool ResetOnStage = false, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).BlendColor(shadow, target, ResetOnStage).PlayTweenLike();

// Graphic
        /// <summary>自动播放：Graphic 的 Tween 叠加式颜色偏移。</summary>
        public static Ani DOBlendColor(this Graphic graphic, Color target, bool ResetOnStage = false, float time = 1)
            => Ani.TweenSet(time, graphic.gameObject).BlendColor(graphic, target, ResetOnStage).PlayTweenLike();

// TextMesh
        /// <summary>自动播放：TextMesh 的 Tween 叠加式颜色偏移。</summary>
        public static Ani DOBlendColor(this TextMesh textMesh, Color target, bool ResetOnStage = false, float time = 1)
            => Ani.TweenSet(time, textMesh.gameObject).BlendColor(textMesh, target, ResetOnStage).PlayTweenLike();

// Material
        /// <summary>自动播放：Material 的 Tween 叠加式颜色偏移。</summary>
        public static Ani DOBlendColor(this Material mat, Color target, bool ResetOnStage = false, float time = 1)
            => Ani.TweenSet(time).BlendColor(mat, target, ResetOnStage).PlayTweenLike();

        /// <summary>自动播放：Material 的指定颜色属性叠加式偏移。</summary>
        public static Ani DOBlendColor(this Material mat, string property, Color target, bool ResetOnStage = true, float time = 1)
            => Ani.TweenSet(time).BlendColor(mat, property, target, ResetOnStage).PlayTweenLike();

#endregion

#region TimeScale

        /// <summary>
        /// 在 <paramref name="time"/> 秒内，把全局 <c>Time.timeScale</c> 从 <paramref name="from"/>
        /// 线性插值到 <paramref name="to"/>，用于慢动作、子弹时间、顿帧恢复等全局时间缩放过渡。
        /// <para/>
        /// <b>必须 unscaled</b>：调速器自身用 <c>Unscaled()</c> 推进，不受 <c>Time.timeScale</c> 影响。
        /// 否则会出现自指——调速器进度被它自己正在改写的 <c>timeScale</c> 缩放，
        /// 实际曲线不再是 <paramref name="from"/> → <paramref name="to"/> 的线性插值；
        /// 当 <c>from</c> 或 <c>to</c> 为 0 时调速器会完全停住，永远到不了目标值。
        /// <para/>
        /// <b>全局单例</b>：<c>Time.timeScale</c> 是全局状态，同时运行多个 <c>DOTimeScale</c>
        /// 会互相覆盖，最后写入者生效。需要切换时请先 <c>SafeKill</c> 旧的，或自行保证不并存。
        /// <para/>
        /// <b>不随场景清理</b>：通过 <c>OnSceneLoaded(LoadedBehavior.None)</c> 标记为场景加载时保留，
        /// 避免切场景时调速器被 <c>Behavior.Dispose</c> 杀掉、<c>Time.timeScale</c> 卡在中间值。
        /// <para/>
        /// 仅影响 <c>Time.timeScale</c> 本身；不改变任何 <c>Ani.speed</c>，也不参与 <c>AniGroup</c> 的
        /// Pause / Resume（对调速器 Pause 会让 <c>timeScale</c> 停在中间值）。
        /// </summary>
        /// <param name="from">起始 <c>Time.timeScale</c>。0 表示全局暂停，1 表示正常速度。</param>
        /// <param name="to">目标 <c>Time.timeScale</c>。</param>
        /// <param name="time">插值时长（秒，按 unscaled 时间计）。</param>
        /// <returns>执行插值的调速器 Ani（OneShot）。播完自动回收，不需要手动 Dispose。</returns>
        public static Ani DOTimeScale(float from, float to, float time)
            => Ani.TweenSet(time).Unscaled() // 必须 unscaled，否则自指
                .CustomFloat(from, to)
                .Setter(static c => Time.timeScale = c.val)
                .OnSceneLoaded(Behavior.None) // 切场景不杀，避免 timeScale 卡中间值
                .PlayTweenLike().Name("*TimeScale");

#endregion

#region Render

        /// <summary>自动播放：把 <see cref="Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。</summary>
        public static Ani DOFontSize(this Text text, int from, int to, float time = 1)
            => Ani.TweenSet(time, text.gameObject).FontSize(text, from, to).PlayTweenLike();

        /// <summary>自动播放：把 <see cref="Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。自动找 Text。</summary>
        public static Ani DOFontSize(this GameObject go, int from, int to, float time = 1)
            => go.GetCompo<Text>(nameof(DOFontSize)).DOFontSize(from, to, time);

        /// <summary>自动播放：把 <see cref="Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。</summary>
        public static Ani DOFontSize(this MonoBehaviour mb, int from, int to, float time = 1)
            => mb.gameObject.DOFontSize(from, to, time);
#if EASYANI_TMP
        /// <summary>自动播放：把 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。</summary>
        public static Ani DOFontSize(this TMP_Text tmp, int from, int to, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).FontSize(tmp, from, to).PlayTweenLike();

        /// <summary>自动播放：把 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>（float 版）。</summary>
        public static Ani DOFontSize(this TMP_Text tmp, float from, float to, float time = 1)
            => Ani.TweenSet(time, tmp.gameObject).FontSize(tmp, from, to).PlayTweenLike();

        /// <summary>自动播放：把 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。自动找 TMP_Text。</summary>
        public static Ani DOFontSizeTMP(this GameObject go, int from, int to, float time = 1)
            => go.GetCompo<TMP_Text>(nameof(DOFontSizeTMP)).DOFontSize(from, to, time);

        /// <summary>自动播放：把 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>。</summary>
        public static Ani DOFontSizeTMP(this MonoBehaviour mb, int from, int to, float time = 1)
            => mb.gameObject.DOFontSizeTMP(from, to, time);

        /// <summary>自动播放：把 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>（float 版）。自动找 TMP_Text。</summary>
        public static Ani DOFontSizeTMP(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<TMP_Text>(nameof(DOFontSizeTMP)).DOFontSize(from, to, time);

        /// <summary>自动播放：把 <see cref="TMP_Text.fontSize"/> 从 <paramref name="from"/> 插值到 <paramref name="to"/>（float 版）。</summary>
        public static Ani DOFontSizeTMP(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOFontSizeTMP(from, to, time);

#endif

        /// <summary>自动播放的叠加式位移偏移。</summary>
        /// <param name="go">目标 GameObject（用其 Transform）。</param>
        /// <param name="offset">位移偏移量（相对量，不是目标位置）。</param>
        /// <param name="ResetOnStage">Loop 每轮开始时是否重新计算增量基准。默认 <c>true</c>。</param>
        /// <param name="local">是否使用 <c>localPosition</c>。默认 <c>false</c>（世界坐标）。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOBlendMove(this GameObject go, Vector3 offset, bool ResetOnStage = true, bool local = false, float time = 1)
            => Ani.TweenSet(time, go).BlendMove(offset, ResetOnStage, local, go.transform).PlayTweenLike();

        /// <summary>自动播放的叠加式位移偏移（xyz 分量版）。</summary>
        public static Ani DOBlendMove(this GameObject go, float x = 0, float y = 0, float z = 0, bool ResetOnStage = true, bool local = false, float time = 1)
            => go.DOBlendMove(new Vector3(x, y, z), ResetOnStage, local, time);

        /// <summary>自动播放的叠加式位移偏移。</summary>
        public static Ani DOBlendMove(this MonoBehaviour mb, Vector3 offset, bool ResetOnStage = true, bool local = false, float time = 1)
            => mb.gameObject.DOBlendMove(offset, ResetOnStage, local, time);

        /// <summary>自动播放的叠加式位移偏移（xyz 分量版）。</summary>
        public static Ani DOBlendMove(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, bool ResetOnStage = true, bool local = false, float time = 1)
            => mb.gameObject.DOBlendMove(x, y, z, ResetOnStage, local, time);

        /// <summary>自动播放的叠加式位移偏移。</summary>
        public static Ani DOBlendMove(this Transform ts, Vector3 offset, bool ResetOnStage = true, bool local = false, float time = 1)
            => ts.gameObject.DOBlendMove(offset, ResetOnStage, local, time);

        /// <summary>自动播放的叠加式位移偏移（xyz 分量版）。</summary>
        public static Ani DOBlendMove(this Transform ts, float x = 0, float y = 0, float z = 0, bool ResetOnStage = true, bool local = false, float time = 1)
            => ts.gameObject.DOBlendMove(x, y, z, ResetOnStage, local, time);

        /// <summary>自动播放的叠加式位移偏移（RectTransform 专用）。</summary>
        /// <param name="rts">目标 RectTransform，走 anchoredPosition。</param>
        /// <param name="offset">位移偏移量（相对量，不是目标位置）。</param>
        /// <param name="ResetOnStage">Loop 每轮开始时是否重新计算增量基准。默认 <c>true</c>。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOBlendMove(this RectTransform rts, Vector3 offset, bool ResetOnStage = true, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).BlendMove(offset, ResetOnStage, false, rts).PlayTweenLike();

        /// <summary>自动播放的叠加式位移偏移（RectTransform + xyz 分量版）。</summary>
        public static Ani DOBlendMove(this RectTransform rts, float x = 0, float y = 0, float z = 0, bool ResetOnStage = true, float time = 1)
            => rts.DOBlendMove(new Vector3(x, y, z), ResetOnStage, time);

        /// <summary>自动播放的叠加式缩放。</summary>
        /// <param name="go">目标 GameObject（用其 Transform）。</param>
        /// <param name="scale">缩放倍率。<c>1</c> 表示不变，<c>2</c> 放大两倍，<c>0.5</c> 缩小一半。</param>
        /// <param name="ResetOnStage">Loop 每轮开始时是否重置倍率基准。默认 <c>true</c>。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOBlendScale(this GameObject go, Vector3 scale, bool ResetOnStage = true, float time = 1)
            => Ani.TweenSet(time, go).BlendScale(scale, ResetOnStage, go.transform).PlayTweenLike();

        /// <summary>自动播放的叠加式缩放（xyz 分量版）。</summary>
        public static Ani DOBlendScale(this GameObject go, float x = 1, float y = 1, float z = 1, bool ResetOnStage = true, float time = 1)
            => go.DOBlendScale(new Vector3(x, y, z), ResetOnStage, time);

        /// <summary>自动播放的叠加式缩放。</summary>
        public static Ani DOBlendScale(this MonoBehaviour mb, Vector3 scale, bool ResetOnStage = true, float time = 1)
            => mb.gameObject.DOBlendScale(scale, ResetOnStage, time);

        /// <summary>自动播放的叠加式缩放（xyz 分量版）。</summary>
        public static Ani DOBlendScale(this MonoBehaviour mb, float x = 1, float y = 1, float z = 1, bool ResetOnStage = true, float time = 1)
            => mb.gameObject.DOBlendScale(x, y, z, ResetOnStage, time);

        /// <summary>自动播放的叠加式缩放。</summary>
        public static Ani DOBlendScale(this Transform ts, Vector3 scale, bool ResetOnStage = true, float time = 1)
            => ts.gameObject.DOBlendScale(scale, ResetOnStage, time);

        /// <summary>自动播放的叠加式缩放（xyz 分量版）。</summary>
        public static Ani DOBlendScale(this Transform ts, float x = 1, float y = 1, float z = 1, bool ResetOnStage = true, float time = 1)
            => ts.gameObject.DOBlendScale(x, y, z, ResetOnStage, time);

        /// <summary>自动播放的叠加式旋转。</summary>
        /// <param name="go">目标 GameObject（用其 Transform）。</param>
        /// <param name="delta">旋转增量（相对量，不是目标旋转）。</param>
        /// <param name="ResetOnStage">Loop 每轮开始时是否重置增量基准。默认 <c>true</c>。</param>
        /// <param name="local">是否读写 <c>localRotation</c>。默认 <c>false</c>。</param>
        /// <param name="space">旋转坐标系。默认 <c>Space.Self</c>（右乘，本地轴）。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOBlendRotate(this GameObject go, Quaternion delta, bool ResetOnStage = true, bool local = false, Space space = Space.Self, float time = 1)
            => Ani.TweenSet(time, go).BlendRotate(delta, ResetOnStage, local, space, go.transform).PlayTweenLike();

        /// <summary>自动播放的叠加式旋转（欧拉角增量版）。</summary>
        public static Ani DOBlendRotate(this GameObject go, Vector3 eulerDelta, bool ResetOnStage = true, bool local = false, Space space = Space.Self, float time = 1)
            => go.DOBlendRotate(Quaternion.Euler(eulerDelta), ResetOnStage, local, space, time);

        /// <summary>自动播放的叠加式旋转（xyz 欧拉角分量版）。</summary>
        public static Ani DOBlendRotate(this GameObject go, float x = 0, float y = 0, float z = 0, bool ResetOnStage = true, bool local = false, Space space = Space.Self, float time = 1)
            => go.DOBlendRotate(Quaternion.Euler(x, y, z), ResetOnStage, local, space, time);

        /// <summary>自动播放的叠加式旋转。</summary>
        public static Ani DOBlendRotate(this MonoBehaviour mb, Quaternion delta, bool ResetOnStage = true, bool local = false, Space space = Space.Self, float time = 1)
            => mb.gameObject.DOBlendRotate(delta, ResetOnStage, local, space, time);

        /// <summary>自动播放的叠加式旋转（欧拉角增量版）。</summary>
        public static Ani DOBlendRotate(this MonoBehaviour mb, Vector3 eulerDelta, bool ResetOnStage = true, bool local = false, Space space = Space.Self, float time = 1)
            => mb.gameObject.DOBlendRotate(eulerDelta, ResetOnStage, local, space, time);

        /// <summary>自动播放的叠加式旋转（xyz 欧拉角分量版）。</summary>
        public static Ani DOBlendRotate(this MonoBehaviour mb, float x = 0, float y = 0, float z = 0, bool ResetOnStage = true, bool local = false, Space space = Space.Self, float time = 1)
            => mb.gameObject.DOBlendRotate(x, y, z, ResetOnStage, local, space, time);

        /// <summary>自动播放的叠加式旋转。</summary>
        public static Ani DOBlendRotate(this Transform ts, Quaternion delta, bool ResetOnStage = true, bool local = false, Space space = Space.Self, float time = 1)
            => ts.gameObject.DOBlendRotate(delta, ResetOnStage, local, space, time);

        /// <summary>自动播放的叠加式旋转（欧拉角增量版）。</summary>
        public static Ani DOBlendRotate(this Transform ts, Vector3 eulerDelta, bool ResetOnStage = true, bool local = false, Space space = Space.Self, float time = 1)
            => ts.gameObject.DOBlendRotate(eulerDelta, ResetOnStage, local, space, time);

        /// <summary>自动播放的叠加式旋转（xyz 欧拉角分量版）。</summary>
        public static Ani DOBlendRotate(this Transform ts, float x = 0, float y = 0, float z = 0, bool ResetOnStage = true, bool local = false, Space space = Space.Self, float time = 1)
            => ts.gameObject.DOBlendRotate(x, y, z, ResetOnStage, local, space, time);

// ================= RectTransform =================
        /// <summary>自动播放：RectTransform 的 anchoredPosition 插值。</summary>
        public static Ani DOMove(this RectTransform rts, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).Move(rts, from, to).PlayTweenLike();

        /// <summary>自动播放：RectTransform 的 anchoredPosition 插值。</summary>
        public static Ani DOAnchorPos(this RectTransform rts, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).AnchorPos(rts, from, to).PlayTweenLike();

        public static Ani DOAnchorPos3D(this RectTransform rts, Vector3 from, Vector3 to, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).AnchorPos3D(rts, from, to).PlayTweenLike();

        public static Ani DOSizeDelta(this RectTransform rts, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).SizeDelta(rts, from, to).PlayTweenLike();

        public static Ani DOAnchorMin(this RectTransform rts, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).AnchorMin(rts, from, to).PlayTweenLike();

        public static Ani DOAnchorMax(this RectTransform rts, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).AnchorMax(rts, from, to).PlayTweenLike();

        public static Ani DOPivot(this RectTransform rts, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).Pivot(rts, from, to).PlayTweenLike();

        public static Ani DOOffsetMin(this RectTransform rts, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).OffsetMin(rts, from, to).PlayTweenLike();

        public static Ani DOOffsetMax(this RectTransform rts, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, rts.gameObject).OffsetMax(rts, from, to).PlayTweenLike();

        /// <summary>GameObject 的 Tween anchoredPosition。自动找 RectTransform。</summary>
        public static Ani DOAnchorPos(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<RectTransform>(nameof(DOAnchorPos)).DOAnchorPos(from, to, time);

        /// <summary>自动播放：GameObject 的 Tween anchoredPosition3D。</summary>
        public static Ani DOAnchorPos3D(this GameObject go, Vector3 from, Vector3 to, float time = 1)
            => go.GetCompo<RectTransform>(nameof(DOAnchorPos3D)).DOAnchorPos3D(from, to, time);

        /// <summary>自动播放：GameObject 的 Tween sizeDelta。</summary>
        public static Ani DOSizeDelta(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<RectTransform>(nameof(DOSizeDelta)).DOSizeDelta(from, to, time);

        /// <summary>自动播放：GameObject 的 Tween anchorMin。</summary>
        public static Ani DOAnchorMin(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<RectTransform>(nameof(DOAnchorMin)).DOAnchorMin(from, to, time);

        /// <summary>自动播放：GameObject 的 Tween anchorMax。</summary>
        public static Ani DOAnchorMax(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<RectTransform>(nameof(DOAnchorMax)).DOAnchorMax(from, to, time);

        /// <summary>自动播放：GameObject 的 Tween pivot。</summary>
        public static Ani DOPivot(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<RectTransform>(nameof(DOPivot)).DOPivot(from, to, time);

        /// <summary>自动播放：GameObject 的 Tween offsetMin。</summary>
        public static Ani DOOffsetMin(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<RectTransform>(nameof(DOOffsetMin)).DOOffsetMin(from, to, time);

        /// <summary>自动播放：GameObject 的 Tween offsetMax。</summary>
        public static Ani DOOffsetMax(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<RectTransform>(nameof(DOOffsetMax)).DOOffsetMax(from, to, time);

// MonoBehaviour
        public static Ani DOAnchorPos(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOAnchorPos(from, to, time);

        public static Ani DOAnchorPos3D(this MonoBehaviour mb, Vector3 from, Vector3 to, float time = 1)
            => mb.gameObject.DOAnchorPos3D(from, to, time);

        public static Ani DOSizeDelta(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOSizeDelta(from, to, time);

        public static Ani DOAnchorMin(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOAnchorMin(from, to, time);

        public static Ani DOAnchorMax(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOAnchorMax(from, to, time);

        public static Ani DOPivot(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOPivot(from, to, time);

        public static Ani DOOffsetMin(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOOffsetMin(from, to, time);

        public static Ani DOOffsetMax(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOOffsetMax(from, to, time);

// ================= Scrollbar =================
        /// <summary>自动播放的 Scrollbar Value 插值。</summary>
        public static Ani DOValue(this Scrollbar scrollbar, float from, float to, float time = 1)
            => Ani.TweenSet(time).Value(scrollbar, from, to).PlayTweenLike();

        /// <summary>自动播放的 GameObject Scrollbar Value 插值。</summary>
        public static Ani DOValueScrollbar(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Scrollbar>(nameof(DOValueScrollbar)).DOValue(from, to, time);

        /// <summary>自动播放的 MonoBehaviour Scrollbar Value 插值。</summary>
        public static Ani DOValueScrollbar(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOValueScrollbar(from, to, time);

// ================= Slider =================
        /// <summary>自动播放的 Slider Value 插值。</summary>
        public static Ani DOValue(this Slider slider, float from, float to, float time = 1)
            => Ani.TweenSet(time).Value(slider, from, to).PlayTweenLike();

        /// <summary>自动播放的 GameObject Slider Value 插值。</summary>
        public static Ani DOValueSlider(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Slider>(nameof(DOValueSlider)).DOValue(from, to, time);

        /// <summary>自动播放的 MonoBehaviour Slider Value 插值。</summary>
        public static Ani DOValueSlider(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOValueSlider(from, to, time);

// ================= Image.fillAmount =================
        /// <summary>自动播放：GameObject 的 Tween fillAmount。</summary>
        public static Ani DOFillAmount(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Image>(nameof(DOFillAmount)).DOFillAmount(from, to, time);

        /// <summary>自动播放：MonoBehaviour 的 Tween fillAmount。</summary>
        public static Ani DOFillAmount(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOFillAmount(from, to, time);

        /// <summary>自动播放：Image 的 Tween fillAmount。</summary>
        public static Ani DOFillAmount(this Image img, float from, float to, float time = 1)
            => Ani.TweenSet(time, img.gameObject).FillAmount(img, from, to).PlayTweenLike();

// ================= LayoutElement =================
        /// <summary>自动播放：LayoutElement 的 Tween flexibleWidth / flexibleHeight。</summary>
        public static Ani DOFlexibleSize(this LayoutElement le, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, le.gameObject).FlexibleSize(le, from, to).PlayTweenLike();

        public static Ani DOFlexibleSize(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<LayoutElement>(nameof(DOFlexibleSize)).DOFlexibleSize(from, to, time);

        public static Ani DOFlexibleSize(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOFlexibleSize(from, to, time);

        /// <summary>自动播放：LayoutElement 的 Tween minWidth / minHeight。</summary>
        public static Ani DOMinSize(this LayoutElement le, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, le.gameObject).MinSize(le, from, to).PlayTweenLike();

        /// <summary>自动播放：LayoutElement 的 Tween preferredWidth / preferredHeight。</summary>
        public static Ani DOPreferredSize(this LayoutElement le, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, le.gameObject).PreferredSize(le, from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 的 Tween minWidth / minHeight。</summary>
        public static Ani DOMinSize(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<LayoutElement>(nameof(DOMinSize)).DOMinSize(from, to, time);

        /// <summary>自动播放：GameObject 的 Tween preferredWidth / preferredHeight。</summary>
        public static Ani DOPreferredSize(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<LayoutElement>(nameof(DOPreferredSize)).DOPreferredSize(from, to, time);

        public static Ani DOMinSize(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOMinSize(from, to, time);

        public static Ani DOPreferredSize(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOPreferredSize(from, to, time);

// ================= Shadow / Outline =================
        /// <summary>自动播放：Shadow / Outline 的 Tween effectDistance。</summary>
        public static Ani DOEffectDistance(this Shadow shadow, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, shadow.gameObject).EffectDistance(shadow, from, to).PlayTweenLike();

        public static Ani DOEffectDistance(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<Shadow>(nameof(DOEffectDistance)).DOEffectDistance(from, to, time);

        public static Ani DOEffectDistance(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOEffectDistance(from, to, time);

        /// <summary>对齐 DOTween 的 DOScale，等价于 DOEffectDistance。</summary>
        public static Ani DOScale(this Outline outline, Vector2 from, Vector2 to, float time = 1)
            => outline.DOEffectDistance(from, to, time);

// ================= ScrollRect =================
        /// <summary>自动播放的 ScrollRect 归一化位置插值。</summary>
        public static Ani DONormalizedPos(this ScrollRect scroll, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, scroll.gameObject).NormalizedPos(scroll, from, to).PlayTweenLike();

        public static Ani DONormalizedPos(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<ScrollRect>(nameof(DONormalizedPos)).DONormalizedPos(from, to, time);

        public static Ani DONormalizedPos(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DONormalizedPos(from, to, time);

// ================= Material =================
        /// <summary>自动播放：Material 的纹理偏移插值。</summary>
        public static Ani DOOffset(this Material mat, string property, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time).Offset(mat, property, from, to).PlayTweenLike();

        /// <summary>自动播放：Material 的纹理缩放插值。</summary>
        public static Ani DOTiling(this Material mat, string property, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time).Tiling(mat, property, from, to).PlayTweenLike();

        /// <summary>自动播放：Material 的指定颜色属性插值。</summary>
        public static Ani DOColor(this Material mat, string property, Color from, Color to, float time = 1)
            => Ani.TweenSet(time).Color(mat, property, from, to).PlayTweenLike();

        /// <summary>自动播放：Material 的指定 float 属性插值。</summary>
        public static Ani DOFloat(this Material mat, string property, float from, float to, float time = 1)
            => Ani.TweenSet(time).Float(mat, property, from, to).PlayTweenLike();

        /// <summary>自动播放：Material 的主纹理偏移插值。</summary>
        public static Ani DOMainTextureOffset(this Material mat, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time).MainTextureOffset(mat, from, to).PlayTweenLike();

        /// <summary>自动播放：Material 的主纹理缩放插值。</summary>
        public static Ani DOMainTextureScale(this Material mat, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time).MainTextureScale(mat, from, to).PlayTweenLike();

// ================= Light =================
        /// <summary>自动播放：Light 的 intensity 插值。</summary>
        public static Ani DOIntensity(this Light light, float from, float to, float time = 1)
            => Ani.TweenSet(time, light.gameObject).Intensity(light, from, to).PlayTweenLike();

        /// <summary>自动播放：Light 的 shadowStrength 插值。</summary>
        public static Ani DOShadowStrength(this Light light, float from, float to, float time = 1)
            => Ani.TweenSet(time, light.gameObject).ShadowStrength(light, from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 的 Light intensity 插值。</summary>
        public static Ani DOIntensity(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Light>(nameof(DOIntensity)).DOIntensity(from, to, time);

        /// <summary>自动播放：GameObject 的 Light shadowStrength 插值。</summary>
        public static Ani DOShadowStrength(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Light>(nameof(DOShadowStrength)).DOShadowStrength(from, to, time);

        public static Ani DOIntensity(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOIntensity(from, to, time);

        public static Ani DOShadowStrength(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOShadowStrength(from, to, time);

// ================= LineRenderer =================
        /// <summary>自动播放：LineRenderer 的颜色对插值。</summary>
        public static Ani DOColor2(this LineRenderer lr, Color2 from, Color2 to, float time = 1)
            => Ani.TweenSet(time, lr.gameObject).Color2(lr, from, to).PlayTweenLike();

        public static Ani DOColor2(this GameObject go, Color2 from, Color2 to, float time = 1)
            => go.GetCompo<LineRenderer>(nameof(DOColor2)).DOColor2(from, to, time);

        public static Ani DOColor2(this MonoBehaviour mb, Color2 from, Color2 to, float time = 1)
            => mb.gameObject.DOColor2(from, to, time);

// ================= TrailRenderer =================
        /// <summary>自动播放：TrailRenderer 的 startWidth / endWidth 一起插值。</summary>
        public static Ani DOResize(this TrailRenderer tr, Vector2 from, Vector2 to, float time = 1)
            => Ani.TweenSet(time, tr.gameObject).Resize(tr, from, to).PlayTweenLike();

        /// <summary>自动播放：TrailRenderer 的 time 插值。</summary>
        public static Ani DOTime(this TrailRenderer tr, float from, float to, float time = 1)
            => Ani.TweenSet(time, tr.gameObject).Time(tr, from, to).PlayTweenLike();

        public static Ani DOResize(this GameObject go, Vector2 from, Vector2 to, float time = 1)
            => go.GetCompo<TrailRenderer>(nameof(DOResize)).DOResize(from, to, time);

        public static Ani DOTime(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<TrailRenderer>(nameof(DOTime)).DOTime(from, to, time);

        public static Ani DOResize(this MonoBehaviour mb, Vector2 from, Vector2 to, float time = 1)
            => mb.gameObject.DOResize(from, to, time);

        public static Ani DOTime(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOTime(from, to, time);

#endregion

#region Camera

        /// <summary>自动播放：Camera 的 aspect 插值。</summary>
        public static Ani DOAspect(this Camera camera, float from, float to, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).Aspect(camera, from, to).PlayTweenLike();

        /// <summary>自动播放：Camera 的 orthographicSize 插值。</summary>
        public static Ani DOOrthoSize(this Camera camera, float from, float to, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).OrthoSize(camera, from, to).PlayTweenLike();

        /// <summary>自动播放：Camera 的 fieldOfView 插值。</summary>
        public static Ani DOFieldOfView(this Camera camera, float from, float to, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).FieldOfView(camera, from, to).PlayTweenLike();

        /// <summary>自动播放：Camera 的 nearClipPlane 插值。</summary>
        public static Ani DONearClipPlane(this Camera camera, float from, float to, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).NearClipPlane(camera, from, to).PlayTweenLike();

        /// <summary>自动播放：Camera 的 farClipPlane 插值。</summary>
        public static Ani DOFarClipPlane(this Camera camera, float from, float to, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).FarClipPlane(camera, from, to).PlayTweenLike();

        /// <summary>自动播放：Camera 的 rect 插值。</summary>
        public static Ani DORect(this Camera camera, Rect from, Rect to, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).Rect(camera, from, to).PlayTweenLike();

        /// <summary>自动播放：Camera 的 pixelRect 插值。</summary>
        public static Ani DOPixelRect(this Camera camera, Rect from, Rect to, float time = 1)
            => Ani.TweenSet(time, camera.gameObject).PixelRect(camera, from, to).PlayTweenLike();

        /// <summary>自动播放：GameObject 的 Camera aspect 插值。</summary>
        public static Ani DOAspect(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Camera>(nameof(DOAspect)).DOAspect(from, to, time);

        /// <summary>自动播放：GameObject 的 Camera orthographicSize 插值。</summary>
        public static Ani DOOrthoSize(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Camera>(nameof(DOOrthoSize)).DOOrthoSize(from, to, time);

        /// <summary>自动播放：GameObject 的 Camera fieldOfView 插值。</summary>
        public static Ani DOFieldOfView(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Camera>(nameof(DOFieldOfView)).DOFieldOfView(from, to, time);

        /// <summary>自动播放：GameObject 的 Camera nearClipPlane 插值。</summary>
        public static Ani DONearClipPlane(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Camera>(nameof(DONearClipPlane)).DONearClipPlane(from, to, time);

        /// <summary>自动播放：GameObject 的 Camera farClipPlane 插值。</summary>
        public static Ani DOFarClipPlane(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Camera>(nameof(DOFarClipPlane)).DOFarClipPlane(from, to, time);

        /// <summary>自动播放：GameObject 的 Camera rect 插值。</summary>
        public static Ani DORect(this GameObject go, Rect from, Rect to, float time = 1)
            => go.GetCompo<Camera>(nameof(DORect)).DORect(from, to, time);

        /// <summary>自动播放：GameObject 的 Camera pixelRect 插值。</summary>
        public static Ani DOPixelRect(this GameObject go, Rect from, Rect to, float time = 1)
            => go.GetCompo<Camera>(nameof(DOPixelRect)).DOPixelRect(from, to, time);

        /// <summary>自动播放：MonoBehaviour 的 Camera aspect 插值。</summary>
        public static Ani DOAspect(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOAspect(from, to, time);

        /// <summary>自动播放：MonoBehaviour 的 Camera orthographicSize 插值。</summary>
        public static Ani DOOrthoSize(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOOrthoSize(from, to, time);

        /// <summary>自动播放：MonoBehaviour 的 Camera fieldOfView 插值。</summary>
        public static Ani DOFieldOfView(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOFieldOfView(from, to, time);

        /// <summary>自动播放：MonoBehaviour 的 Camera nearClipPlane 插值。</summary>
        public static Ani DONearClipPlane(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DONearClipPlane(from, to, time);

        /// <summary>自动播放：MonoBehaviour 的 Camera farClipPlane 插值。</summary>
        public static Ani DOFarClipPlane(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOFarClipPlane(from, to, time);

        /// <summary>自动播放：MonoBehaviour 的 Camera rect 插值。</summary>
        public static Ani DORect(this MonoBehaviour mb, Rect from, Rect to, float time = 1)
            => mb.gameObject.DORect(from, to, time);

        /// <summary>自动播放：MonoBehaviour 的 Camera pixelRect 插值。</summary>
        public static Ani DOPixelRect(this MonoBehaviour mb, Rect from, Rect to, float time = 1)
            => mb.gameObject.DOPixelRect(from, to, time);

        /// <summary>
        /// 自动播放的相机切换：把相机的“位置 + 旋转”同时过渡到 <paramref name="pos"/> / <paramref name="rot"/>。
        /// <para/>
        /// 等价于 <c>cam.gameObject.DOMoveAndRotateTo(pos, rot, ease, time)</c>，
        /// 但语义更贴“相机切换”（第一/第三人称、过场镜头）。
        /// </summary>
        /// <param name="cam">目标相机。</param>
        /// <param name="pos">目标位置。</param>
        /// <param name="rot">目标旋转。</param>
        /// <param name="ease">移动和旋转共用的缓动类型。默认 <see cref="Ease.InOutSine"/>（切换更平滑）。</param>
        /// <param name="time">持续时间（秒）。默认 0.3。</param>
        public static Ani DOCameraSwitch(this Camera cam, Vector3 pos, Quaternion rot,
            Ease ease = Ease.InOutSine, float time = 0.3f)
            => cam.gameObject.DOMoveAndRotateTo(pos, rot, ease, time);

#endregion

#region Animator

        /// <summary>
        /// 直接启动 AnimatorSpeed 插值计算：
        /// </summary>
        public static Ani DOAnimatorSpeed(this Animator anim, float from, float to, float time = 1)
            => Ani.TweenSet(time, anim.gameObject).AnimatorSpeed(anim, from, to).PlayTweenLike();

        /// <summary>
        /// 直接启动 AnimatorSpeed 的 go 版本：
        /// </summary>
        public static Ani DOAnimatorSpeed(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<Animator>(nameof(DOAnimatorSpeed)).DOAnimatorSpeed(from, to, time);

        /// <summary>
        /// 直接启动 AnimatorSpeed 的 mb 版本：
        /// </summary>
        public static Ani DOAnimatorSpeed(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOAnimatorSpeed(from, to, time);

#endregion
    }
}