using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EasyAniLib
{
    /// <summary>
    /// 当鼠标指针悬浮在 Button 上时，对 Button 的 Image 和子物体 Graphic 进行颜色渐变。
    /// 支持两种模式：Gradient（多关键点曲线）或 From/To（两段式）。
    /// Enter：正向播；Exit：反向播。time 为 0 时直接切到对应端的颜色。
    /// Graphic 可以是 Text、TextMeshProUGUI 或其他 Graphic 子类。
    /// </summary>
    [AddComponentMenu("EasyAni/UI/EasyAni-ButtonHoverFx")]
    public class EasyAniButtonHoverFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("是否使用 Gradient。勾上走 gradient，不勾走 from / to。")]
        public bool useGradient;

        // ---------------- Gradient 模式 ----------------

        [Tooltip("Image 的颜色渐变。t=0 为初始色，t=1 为悬浮色。useGradient = true 时使用。")]
        public Gradient imgGradient;

        [Tooltip("文本的颜色渐变。t=0 为初始色，t=1 为悬浮色。useGradient = true 时使用。")]
        public Gradient textGradient;

        // ---------------- From / To 模式 ----------------

        [Tooltip("Image 的起始颜色。useGradient = false 时使用。")]
        public Color imgFrom = Color.black;

        [Tooltip("Image 的目标颜色。useGradient = false 时使用。")]
        public Color imgTo = Color.white;

        [Tooltip("文本的起始颜色。useGradient = false 时使用。")]
        public Color textFrom = Color.white;

        [Tooltip("文本的目标颜色。useGradient = false 时使用。")]
        public Color textTo = Color.black;

        // ---------------- 公共 ----------------

        [Space(10)]
        [Tooltip("颜色过渡时间（秒）。0 表示立即切换。")]
        public float time = 0.1f;

        [Tooltip(MonoCommon.AdvancedTooltip)]
        public MonoAdvanced advanced;

        Image img;
        Graphic text;

        [HideInInspector]
        public Ani imgAni, textAni;

        void Awake()
        {
            if ((img = GetComponent<Image>()) == null)
                throw Log.NewMissingComponentException($"{nameof(EasyAniButtonHoverFX)} ：当前物体上没有 Image 组件");

            if ((text = this.GetChildComponent<Graphic>()) == null)
                throw Log.NewMissingComponentException($"{nameof(EasyAniButtonHoverFX)} ：子物体上没有找到 Graphic 组件");

            if (time < 0) time = 0;
        }

        void OnEnable()
        {
            imgAni.SafeResume();
            textAni.SafeResume();
        }

        void OnDisable()
        {
            imgAni.SafePause();
            textAni.SafePause();
        }

        public void OnPointerEnter(PointerEventData eventData) => ButtonFade(false);
        public void OnPointerExit(PointerEventData eventData) => ButtonFade(true);

        void ButtonFade(bool backward)
        {
            imgAni.SafeDispose();
            textAni.SafeDispose();

            if (useGradient) FadeGradient(backward);
            else FadeColor(backward);
        }

        // ---------------- Gradient 模式 ----------------

        void FadeGradient(bool backward)
        {
            if (time == 0)
            {
                img.color = imgGradient.Evaluate(backward ? 0f : 1f);
                text.color = textGradient.Evaluate(backward ? 0f : 1f);
                return;
            }

            imgAni = img.DOGradientColor(imgGradient, time).Backwards(backward)
                .MonoSettings("EasyAniButtonHoverFx-ImgGradient", advanced);

            textAni = text.DOGradientColor(textGradient, time).Backwards(backward)
                .MonoSettings("EasyAniButtonHoverFx-TextGradient", advanced);
        }

        // ---------------- From / To 模式 ----------------

        void FadeColor(bool backward)
        {
            if (time == 0)
            {
                img.color = backward ? imgFrom : imgTo;
                text.color = backward ? textFrom : textTo;
                return;
            }

            imgAni = img.DOColor(backward ? imgTo : imgFrom, backward ? imgFrom : imgTo, time)
                .MonoSettings("EasyAniButtonHoverFx-ImgColor", advanced);

            textAni = text.DOColor(backward ? textTo : textFrom, backward ? textFrom : textTo, time)
                .MonoSettings("EasyAniButtonHoverFx-TextColor", advanced);
        }
    }
}