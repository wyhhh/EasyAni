using EasyAniLib;
using UnityEngine;
using UnityEngine.Rendering;

sealed class Card : MonoBehaviour
{
    GameObject go;
    internal Transform ts;
    SortingGroup sg;

    internal void Init()
    {
        go = gameObject;
        ts = transform;
        sg = GetComponent<SortingGroup>();
    }

    Ani hoverAni, hoverScaleAni;
    const float hoverTime = 0.25f;

    // 当鼠标悬停时，我们摆正位置，并放大纸牌：
    // 真正的实现：
    internal void CardOnMouseEnter(Vector3 handPos)
    {
        DOHoverAni(hoverTime, handPos + new Vector3(0, 2f), Quaternion.identity);
        sg.sortingOrder = 10;
    }

    internal void CardOnMouseExit(Vector3 handPos, Quaternion handRot)
    {
        DOHoverAni(hoverAni.GetElapsedTime(hoverTime), handPos, handRot);
        sg.sortingOrder = 0;
    }

    // 抽象一下，方便 enter / exit 使用：
    void DOHoverAni(float time, Vector3 targetPos, Quaternion rot, Ease ease = Ease.OutCubic)
    {
        hoverAni = Ani.OneShot(time, go)
            .MoveTo(targetPos).EaseMode(ease)
            // 这里要用space world是因为父级本身有旋转，所以这样才能
            // 正确工作：
            .RotateTo(rot).SpaceWorld().EaseMode(ease)
            .Replace(hoverAni)
            .OnGoDestroy() // 同样需要
            .Play();
    }
}