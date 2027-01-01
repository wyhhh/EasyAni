using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
#region Move

        Ani MoveAndSet(Vector3 toOrOffset, bool offset)
        {
            core.CheckAndSetTween(TweenType.Move);

            // 注意这里是target stage，而不是curStage，因为这是正在运行的stage：
            _Stage().AddMove(toOrOffset, offset);
            return this;
        }


#endregion

#region Scale

        Ani AddScale(Vector3 targetOfOffset, bool offset)
        {
            core.CheckAndSetTween(TweenType.Scale);
            _Stage().AddScale(targetOfOffset, offset);
            return this;
        }

#endregion

#region Rotate

        internal Ani RotateAndSet(Quaternion toOrOffset, bool offset)
        {
            core.CheckAndSetTween(TweenType.Rotate);

            _Stage().AddRotate(toOrOffset, offset);
            return this;
        }


#endregion

#region RotateEuler

        Ani AddEulerRotate(Vector3 toOrOffset, bool offset)
        {
            core.CheckAndSetTween(TweenType.RotateEuler);

            _Stage().AddRotateEuler(toOrOffset, offset);
            return this;
        }

#endregion
    }
}