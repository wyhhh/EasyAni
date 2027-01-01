using System.Collections.Generic;
using EasyAniLib;
using UnityEngine;

sealed class HandMgr : MonoBehaviour
{
    public CardSlot cardSlotPrefab;
    // 手牌曲线：
    public BezierSO handCurve;
    // 最大手牌数：
    public int maxHandCnt;

    // 卡牌生成点：
    public Transform cardsTs, spawnPoint;
    readonly List<CardSlot> handCards = new(10);

    // 手牌的中心位置，等于第二个控制点的位置：
    Vector3 center;

    void Awake()
    {
        EasyAni.Init();
        center = handCurve.points[1].position;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            DrawCard();
        }
        else if (Input.GetKeyDown(KeyCode.Backspace))
            DiscardCard();
    }

    // 添加一个卡牌：
    void DrawCard()
    {
        if (handCards.Count >= maxHandCnt) return;

        var cardSlot = Instantiate(cardSlotPrefab, spawnPoint.position, Quaternion.identity).Init();
        cardSlot.go.Show();
        // 这里设置cards：
        cardSlot.ts.parent = cardsTs;

        handCards.Add(cardSlot);
        UpdateCards();
    }

    void DiscardCard()
    {
        if (handCards.Count == 0) return;

        Destroy(handCards[^1].go);

        handCards.RemoveAt(handCards.Count - 1);
        UpdateCards();
    }


    // 更新卡牌：
    void UpdateCards()
    {
        switch (handCards.Count)
        {
            // 为0直接return：
            case 0: return;
            case 1:
                PositionCard(0, handCards[0], center, Vector3.right);
                return;
            default:
                handCurve.SampleCoreWithTangent(static (i, pos, tan, mgr) => PositionCard(i, mgr.handCards[i], pos, tan),
                    this, handCards.Count - 1, true, normalized: true);
                break;
        }
    }

    static void PositionCard(int index, CardSlot cardSlot, Vector3 pos, Vector3 tan)
    {
        // 并且同步设置sortingOrder：
        // 通过设置z轴来提升，不过z轴太大会影响效果，所以只给一点：
        pos.z = index * -0.00000001f;

        // 手牌：卡片底边贴曲线，上方朝法线
        var rot = Quaternion.Euler(0, 0, new Vector2(-tan.y, tan.x).DirAngle() - 90);

        // 如果有位置不等于0，说明没归位，需要手动归位：
        // 这里还是要先把每个都停止，如果只停止一个，那么其他的在
        // 这个update中可能会碰到，那么位置就不对了：
        if (cardSlot.card.ts.localPosition != Vector3.zero)
            cardSlot.card.CardOnMouseExit(pos, rot);

        // 然后让card动画到这个位置：
        cardSlot.handMoveAni = cardSlot.go.DOMoveTo(pos, 0.25f).EaseOutSine()
            .OnGoDestroy()
            // 添加一个updating cards组，如果存在，说明可能更新：
            .Replace(cardSlot.handMoveAni).Group("UpdatingCards");

        cardSlot.HandRotateAni = cardSlot.go.DORotateTo(rot, 0.25f)
            .EaseOutSine()
            .OnGoDestroy()
            .Replace(cardSlot.HandRotateAni).Group("UpdatingCards");
    }
}