using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EasyAniLib
{
    /// <summary>
    /// GradientColor 的目标类型。不含 Auto，因为 GradientColor 直接捕获组件引用，不自动查找。
    /// </summary>
    public enum GradientTarget
    {
        Image,
        Sprite,
        Light,
        Camera,
        Shadow,
        Graphic,
        TextMesh,
        Material,
    }

    /// <summary>
    /// 当鼠标指针悬浮在物体上时，对指定的颜色组件进行渐变。
    /// 支持两种模式：
    /// - From/To（两段式）：用 colorTarget 指定颜色目标。
    /// - Gradient（多关键点曲线）：用 gradientTarget 指定目标。
    /// Enter：正向播；Exit：反向播。time 为 0 时直接切到对应端的颜色。
    /// </summary>
    [AddComponentMenu("EasyAni/UI/EasyAni-ColorHoverFx")]
    public class EasyAniColorHoverFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("是否使用 Gradient。勾上走 gradient，不勾走 from / to。")]
        public bool useGradient;

        // ---------------- Gradient 模式 ----------------

        [Tooltip("颜色渐变。t=0 为初始色，t=1 为悬浮色。useGradient = true 时使用。")]
        public Gradient gradient;

        [Tooltip("Gradient 的目标类型。useGradient = true 时使用。")]
        public GradientTarget gradientTarget = GradientTarget.Image;

        // ---------------- From / To 模式 ----------------

        [Tooltip("起始颜色。useGradient = false 时使用。")]
        public Color from = Color.black;

        [Tooltip("目标颜色。useGradient = false 时使用。")]
        public Color to = Color.white;

        [Tooltip("颜色目标类型。useGradient = false 时使用。")]
        public ColorTarget colorTarget = ColorTarget.Auto;

        // ---------------- 公共 ----------------

        [Tooltip("Material 目标。gradientTarget / colorTarget = Material 时使用。")]
        public Material material;

        [Tooltip("颜色过渡时间（秒）。0 表示立即切换。")]
        public float time = 0.1f;

        [Space(10)]
        [Tooltip(MonoCommon.AdvancedTooltip)]
        public MonoAdvanced advanced;

        [HideInInspector]
        public Ani ani;

        void Awake()
        {
            if (time < 0) time = 0;
        }

        void OnEnable() => ani.SafeResume();
        void OnDisable() => ani.SafePause();

        public void OnPointerEnter(PointerEventData eventData) => Fade(false);
        public void OnPointerExit(PointerEventData eventData) => Fade(true);

        void Fade(bool backward)
        {
            ani.SafeDispose();

            if (useGradient) FadeGradient(backward);
            else FadeColor(backward);
        }

        // ---------------- Gradient 模式 ----------------

        void FadeGradient(bool backward)
        {
            if (time == 0)
            {
                SetGradientColorAt(gradient.Evaluate(backward ? 0f : 1f));
                return;
            }

            ani = (gradientTarget switch
            {
                GradientTarget.Image => GetCompo<Image>().DOGradientColor(gradient, time),
                GradientTarget.Sprite => GetCompo<SpriteRenderer>().DOGradientColor(gradient, time),
                GradientTarget.Light => GetCompo<Light>().DOGradientColor(gradient, time),
                GradientTarget.Camera => GetCompo<Camera>().DOGradientColor(gradient, time),
                GradientTarget.Shadow => GetCompo<Shadow>().DOGradientColor(gradient, time),
                GradientTarget.Graphic => GetCompo<Graphic>().DOGradientColor(gradient, time),
                GradientTarget.TextMesh => GetCompo<TextMesh>().DOGradientColor(gradient, time),
                GradientTarget.Material => GetMaterial().DOGradientColor(gradient, time),
                _ => throw new ArgumentOutOfRangeException(nameof(gradientTarget), gradientTarget, null),
            }).Backwards(backward).MonoSettings(nameof(EasyAniColorHoverFx), advanced);
        }

        void SetGradientColorAt(Color c)
        {
            switch (gradientTarget)
            {
                case GradientTarget.Image: GetCompo<Image>().color = c; break;
                case GradientTarget.Sprite: GetCompo<SpriteRenderer>().color = c; break;
                case GradientTarget.Light: GetCompo<Light>().color = c; break;
                case GradientTarget.Camera: GetCompo<Camera>().backgroundColor = c; break;
                case GradientTarget.Shadow: GetCompo<Shadow>().effectColor = c; break;
                case GradientTarget.Graphic: GetCompo<Graphic>().color = c; break;
                case GradientTarget.TextMesh: GetCompo<TextMesh>().color = c; break;
                case GradientTarget.Material: GetMaterial().color = c; break;
                default: throw new ArgumentOutOfRangeException(nameof(gradientTarget), gradientTarget, null);
            }
        }

        // ---------------- From / To 模式 ----------------

        void FadeColor(bool backward)
        {
            if (time == 0)
            {
                SetColorAt(backward ? from : to);
                return;
            }

            ani = this.DOColor(backward ? to : from, backward ? from : to, time).Target(colorTarget, material)
                .MonoSettings(nameof(EasyAniColorHoverFx), advanced);
        }

        void SetColorAt(Color c)
        {
            switch (colorTarget)
            {
                case ColorTarget.Image: GetCompo<Image>().color = c; break;
                case ColorTarget.Sprite: GetCompo<SpriteRenderer>().color = c; break;
                case ColorTarget.Light: GetCompo<Light>().color = c; break;
                case ColorTarget.Camera: GetCompo<Camera>().backgroundColor = c; break;
                case ColorTarget.Shadow: GetCompo<Shadow>().effectColor = c; break;
                case ColorTarget.Graphic: GetCompo<Graphic>().color = c; break;
                case ColorTarget.TextMesh: GetCompo<TextMesh>().color = c; break;
                case ColorTarget.Material: GetMaterial().color = c; break;
                case ColorTarget.Auto: SetColorAuto(c); break;
                default: throw new ArgumentOutOfRangeException(nameof(colorTarget), colorTarget, null);
            }
        }


        /// <summary>
        /// 自动查找并直接设色。
        /// </summary>
        void SetColorAuto(Color c)
        {
            if (TryGetComponent<Image>(out var img))
            {
                img.color = c;
                return;
            }

            if (TryGetComponent<SpriteRenderer>(out var sr))
            {
                sr.color = c;
                return;
            }

            if (TryGetComponent<Light>(out var light))
            {
                light.color = c;
                return;
            }

            if (TryGetComponent<Camera>(out var cam))
            {
                cam.backgroundColor = c;
                return;
            }

            if (TryGetComponent<Shadow>(out var shadow))
            {
                shadow.effectColor = c;
                return;
            }

            if (TryGetComponent<Graphic>(out var graphic))
            {
                graphic.color = c;
                return;
            }

            if (TryGetComponent<TextMesh>(out var tm))
            {
                tm.color = c;
                return;
            }

            throw Log.NewMissingComponentException($"{nameof(EasyAniColorHoverFx)} ：colorTarget = Auto 但当前物体上找不到可用的颜色组件");
        }

        // ---------------- 辅助 ----------------

        /// <summary>
        /// 取当前物体上的组件，找不到抛异常。
        /// </summary>
        T GetCompo<T>() where T : Component
        {
            if (TryGetComponent<T>(out var c)) return c;

            throw Log.NewMissingComponentException($"{nameof(EasyAniColorHoverFx)} ：当前物体上没有 {typeof(T).Name} 组件");
        }

        /// <summary>
        /// 取 Material。优先用字段，字段为空时尝试从 Renderer 上取。
        /// </summary>
        Material GetMaterial()
        {
            if (material != null) return material;

            if (TryGetComponent<Renderer>(out var r) && r.sharedMaterial != null)
                return r.sharedMaterial;

            throw Log.NewMissingReferenceException($"{nameof(EasyAniColorHoverFx)} ：未指定 Material，且当前物体上没有可用的 Renderer");
        }
    }
}