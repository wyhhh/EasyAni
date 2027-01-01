using System;
using EasyAniLib;
using UnityEngine;

partial struct Tween_
{
    void ApplyColor(AniCore core, bool stageBegin, float t, bool swap)
    {
        InitColor(core);
        
        if (stageBegin) InitColorOnBegin(core);

        var color = ColorLerp(t, swap);

        color = SnapArith(core, color, stageBegin, ref data.color.snap);

        // 然后每帧调用这个即可：
        SetColor(color);
    }

    void InitColorOnBegin(AniCore core)
    {
        if (Reset(core, data.color.onLoop, ref data.color.reset)) return;

        SetColorFrom();
        SetColorTo();
        // 实现fade其实只需要把target调成等于from即可：
        SetFadeTo();
    }

    void SetFadeTo()
    {
        if (data.color.fade)
            // 那么复制from的rgb，只留下自己的a即可：
            data.color.to = new(data.color.from.r, data.color.from.g, data.color.from.b,
                data.color.to.a);
    }

    void SetColorFrom()
    {
        // 如果没有setFrom，那么不管是不是fade，都是=原来的：
        // -----------------------
        // 如果没有设置from，那么获取一下：
        // 这里不管是不是fade模式都是ok的，因为没有设置必定使用原始的color：
        if (!data.color.setFrom) data.color.from = GetColor(data.color.colorTarget);
        // 这里就是set了from，同时是fade，那么需要修正下fade下的rgb
        // 因为fade时的rgb是脏数据：
        else if (data.color.fade)
        {
            var origin = GetColor(data.color.colorTarget);

            data.color.from = new(origin.r, origin.g, origin.b,
                data.color.from.a);
        }
    }

    Color GetColor(ColorTarget target)
    {
        // 此时这些组件一定不为null，因为已经初始化到objs了：
        return target switch
        {
            ColorTarget.Image => objs.color.image.GetColor(),
            ColorTarget.Sprite => objs.color.sr.GetColor(),
            ColorTarget.Light => objs.color.light.GetColor(),
            ColorTarget.Camera => objs.color.camera.GetColor(),
            ColorTarget.Shadow => objs.color.shadow.GetColor(),
            ColorTarget.Graphic => objs.color.graphic.GetColor(),
            ColorTarget.TextMesh => objs.color.textMesh.GetColor(),
            ColorTarget.Material => objs.color.material.GetColor(),
            _ => throw new ArgumentOutOfRangeException(nameof(target), target, null)
        };
    }

    // 做一个优化就是每次先把对象统一设置到objs，如果objs的为null
    // 的话，这样不用运行时再去判断了：
    void InitColorCompo(AniCore core)
    {
        switch (data.color.colorTarget)
        {
            case ColorTarget.Image:
                objs.color.image ??= core.compos.image;
                break;
            case ColorTarget.Sprite:
                objs.color.sr ??= core.compos.sr;
                break;
            case ColorTarget.Light:
                objs.color.light ??= core.compos.light;
                break;
            case ColorTarget.Camera:
                objs.color.camera ??= core.compos.camera;
                break;
            case ColorTarget.Shadow:
                objs.color.shadow ??= core.compos.shadow;
                break;
            case ColorTarget.Graphic:
                objs.color.graphic ??= core.compos.graphic;
                break;
            case ColorTarget.TextMesh:
                objs.color.textMesh ??= core.compos.textMesh;
                break;
            // 如果是材质，那么不需要设置：
            case ColorTarget.Material:
                break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException();
#endif
        }
    }

    // 这里就是真正调用Set Color的地方，即有存的objs的image比如的引用
    // 就用，不然就使用goData的：
    void SetColor(Color color)
    {
        // 这里假定下颜色类型一定Auto，因为正常情况是Auto在InitState检查时也会报错了：
        Assert.That(data.color.colorTarget != ColorTarget.Auto);
        
        switch (data.color.colorTarget)
        {
            case ColorTarget.Image:
                objs.color.image.SetColor(color);
                break;
            case ColorTarget.Sprite:
                objs.color.sr.SetColor(color);
                break;
            case ColorTarget.Light:
                objs.color.light.SetColor(color);
                break;
            case ColorTarget.Camera:
                objs.color.camera.SetColor(color);
                break;
            case ColorTarget.Shadow:
                objs.color.shadow.SetColor(color);
                break;
            case ColorTarget.Graphic:
                objs.color.graphic.SetColor(color);
                break;
            case ColorTarget.TextMesh:
                objs.color.textMesh.SetColor(color);
                break;
            case ColorTarget.Material:
                objs.color.material.SetColor(color);
                break;
#if UNITY_EDITOR
            default: throw new ArgumentOutOfRangeException(nameof(data.color.colorTarget), data.color.colorTarget, null);
#endif
        }
    }

    void InitColor(AniCore ani)
    {
        if (Init(ref data.color.init)) return;

        InitColorCompo(ani);
    }
}