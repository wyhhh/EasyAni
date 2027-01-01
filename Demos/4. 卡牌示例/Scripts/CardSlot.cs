using EasyAniLib;
using UnityEngine;

// 外部卡牌的父级，用于检测鼠标悬停事件和分发牌：
sealed class CardSlot : MonoBehaviour
{
    public Card card;
    internal GameObject go;
    internal Transform ts;

    // 这里为什么要提前存储，因为
    internal Vector3 handPos;
    internal Quaternion handRot;

    // 用于让上一个停止：
    internal Ani handMoveAni, HandRotateAni;

    internal CardSlot Init()
    {
        go = gameObject;
        ts = transform;

        card.Init();
        return this;
    }
    
    
    // 代理：
    void OnMouseEnter()
    {
        // 如果存在这个group，说明正在更新，那么不处理当前逻辑：
        if (Group.Exists("UpdatingCards")) return;

        card.CardOnMouseEnter(ts.position);
    }

    internal void OnMouseExit()
    {
        // 同样的，也需要return：
        if (Group.Exists("UpdatingCards")) return;
        
        card.CardOnMouseExit(ts.position, ts.rotation);
    }
}