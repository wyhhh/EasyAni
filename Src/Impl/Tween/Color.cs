using System;
using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
#region Color

        Ani ColorAndSet(Color toOrOffset, bool offset, bool fade)
        {
            // 因为更新组件需要在每次play前，那么如果正在运行，那么
            // 可能需要用的组件没有更新，从而报错，所以在运行时不能添加
            // -----------------------------------------------------------
            // 这个检查不用放到impl中，所以下面只在ColorCfg中用，而
            // 那里的实现已经包含这个检查了：
            if (CheckRunningOnColorTween(nameof(Color))) return this;

            ColorAndSetImpl(toOrOffset, offset, fade);
            return this;
        }

        internal void ColorAndSetImpl(Color toOrOffset, bool offset, bool fade)
        {
            // 可能需要用的组件没有更新，从而报错，所以在运行时不能添加
            core.CheckAndSetTween(TweenType.Color);
            // 注意这里是target stage，而不是curStage，因为这是正在运行的stage：

            _Stage().AddColor(toOrOffset, offset, fade);
        }

        internal bool CheckRunningOnColorTween(string tweenName)
        {
            if (core.isRunning)
            {
                Log.Warning($"不能在Ani [{name}] 运行时添加 {tweenName}  Tween，已忽略");
                return true;
            }

            return false;
        }

#endregion

        // 目前专供给CanvasGroup使用：

#region Alpha

        Ani TargetAndSet(TweenRef tweenRef,AlphaTarget alphaTarget, object target)
        {
            ref var tween = ref ToTween_ofBindStage(tweenRef, nameof(Target));
            
            SetAlphaTarget(ref tween, alphaTarget, target);
            return this;
        }

        internal void SetAlphaTarget(ref Tween_ tween, AlphaTarget alphaTarget, object target)
        {
            switch (alphaTarget)
            {
                case AlphaTarget.CanvasGroup:
                    if (target != null && target is not CanvasGroup)
                        throw TargetInvalidException(nameof(Alpha), nameof(CanvasGroup), target);

                    tween.objs.alpha.cg = (CanvasGroup)target;
                    break;
#if UNITY_EDITOR
                default: throw new ArgumentOutOfRangeException(nameof(alphaTarget), alphaTarget, null);
#endif
            }

            tween.data.alpha.alphaTarget = alphaTarget;
            core.initState.SetLastAlphaTarget(alphaTarget, target);
        }



        Ani AlphaAndSet(float toOrOffset, bool offset)
        {
            if (CheckRunningOnColorTween(nameof(Alpha))) return this;

            core.CheckAndSetTween(TweenType.Alpha);

            _Stage().AddAlpha(toOrOffset, offset);
            return this;
        }

#endregion
    }
}