using UnityEngine;

namespace EasyAniLib
{
    partial struct Ani
    {
#region Custom

        Ani CustomAndSet(object target, object from, object to, bool getter)
        {
            // target可以不检查，即允许为null：
            core.CheckAndSetTween(TweenType.Custom);
            ThrowIfFromToNull(from, to, nameof(CustomLite));

            _Stage().AddCustom(target, from, to, getter);
            return this;
        }
        
        void ThrowIfFromToNull(object from, object to, string method, TweenType? type = null)
        {
            if (from == null || to == null)
                throw Log.NewArgumentNullException("from/to", $"Ani \"{name}\" 在添加 {(type.HasValue ? type : method)} 时，from 和 to 都不能为 null");
        }
#endregion

#region CustomLite

        Ani CustomLiteAndSet(LiteCb cb)
        {
            core.CheckAndSetTween(TweenType.CustomLite);

            _Stage().AddCustomLite(cb);
            return this;
        }

#endregion

#region CustomByte

        // 这里和getter版本的差别在于，getter的可以抽象为存两个object，
        // 但是这里的必须是明确的data类型：
        Ani CustomByteAndSet(byte from, byte to)
        {
            core.CheckAndSetTween(TweenType.CustomByte);

            var tween = Tween_.FromType(TweenType.CustomByte);
            tween.data.customByte.from = from;
            tween.data.customByte.to = to;

            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomSByte

        Ani CustomSByteAndSet(sbyte from, sbyte to)
        {
            core.CheckAndSetTween(TweenType.CustomSByte);
            var tween = Tween_.FromType(TweenType.CustomSByte);
            tween.data.customSByte.from = from;
            tween.data.customSByte.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomShort

        Ani CustomShortAndSet(short from, short to)
        {
            core.CheckAndSetTween(TweenType.CustomShort);
            var tween = Tween_.FromType(TweenType.CustomShort);
            tween.data.customShort.from = from;
            tween.data.customShort.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomUShort

        Ani CustomUshortAndSet(ushort from, ushort to)
        {
            core.CheckAndSetTween(TweenType.CustomUShort);
            var tween = Tween_.FromType(TweenType.CustomUShort);
            tween.data.customUshort.from = from;
            tween.data.customUshort.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomChar

        Ani CustomCharAndSet(char from, char to)
        {
            core.CheckAndSetTween(TweenType.CustomChar);
            var tween = Tween_.FromType(TweenType.CustomChar);
            tween.data.customChar.from = from;
            tween.data.customChar.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomInt

        Ani CustomIntAndSet(int from, int to)
        {
            core.CheckAndSetTween(TweenType.CustomInt);

            var tween = Tween_.FromType(TweenType.CustomInt);
            tween.data.customInt.from = from;
            tween.data.customInt.to = to;

            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomUInt

        Ani CustomUIntAndSet(uint from, uint to)
        {
            core.CheckAndSetTween(TweenType.CustomUInt);
            var tween = Tween_.FromType(TweenType.CustomUInt);
            tween.data.customUint.from = from;
            tween.data.customUint.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomLong

        Ani CustomLongAndSet(long from, long to)
        {
            core.CheckAndSetTween(TweenType.CustomLong);
            var tween = Tween_.FromType(TweenType.CustomLong);
            tween.data.customLong.from = from;
            tween.data.customLong.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomULong

        Ani CustomULongAndSet(ulong from, ulong to)
        {
            core.CheckAndSetTween(TweenType.CustomULong);
            var tween = Tween_.FromType(TweenType.CustomULong);
            tween.data.customUlong.from = from;
            tween.data.customUlong.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomFloat

        Ani CustomFloatAndSet(float from, float to)
        {
            core.CheckAndSetTween(TweenType.CustomFloat);

            var tween = Tween_.FromType(TweenType.CustomFloat);
            tween.data.customFloat.from = from;
            tween.data.customFloat.to = to;

            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomDouble

        Ani CustomDoubleAndSet(double from, double to)
        {
            core.CheckAndSetTween(TweenType.CustomDouble);
            var tween = Tween_.FromType(TweenType.CustomDouble);
            tween.data.customDouble.from = from;
            tween.data.customDouble.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomDecimal

        Ani CustomDecimalAndSet(decimal from, decimal to)
        {
            core.CheckAndSetTween(TweenType.CustomDecimal);
            var tween = Tween_.FromType(TweenType.CustomDecimal);
            tween.data.customDecimal.from = from;
            tween.data.customDecimal.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomVec2

        Ani CustomVec2AndSet(Vector2 from, Vector2 to)
        {
            core.CheckAndSetTween(TweenType.CustomVec2);
            var tween = Tween_.FromType(TweenType.CustomVec2);
            tween.data.customVec2.from = from;
            tween.data.customVec2.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomVec3

        Ani CustomVec3AndSet(Vector3 from, Vector3 to)
        {
            core.CheckAndSetTween(TweenType.CustomVec3);
            var tween = Tween_.FromType(TweenType.CustomVec3);

            tween.data.customVec3.from = from;
            tween.data.customVec3.to = to;

            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomVec4

        Ani CustomVec4AndSet(Vector4 from, Vector4 to)
        {
            core.CheckAndSetTween(TweenType.CustomVec4);
            var tween = Tween_.FromType(TweenType.CustomVec4);

            tween.data.customVec4.from = from;
            tween.data.customVec4.to = to;

            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomColor

        Ani CustomColorAndSet(Color from, Color to)
        {
            core.CheckAndSetTween(TweenType.CustomColor);
            var tween = Tween_.FromType(TweenType.CustomColor);

            tween.data.customColor.from = from;
            tween.data.customColor.to = to;

            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomRect

        Ani CustomRectAndSet(Rect from, Rect to)
        {
            core.CheckAndSetTween(TweenType.CustomRect);
            var tween = Tween_.FromType(TweenType.CustomRect);

            tween.data.customRect.from = from;
            tween.data.customRect.to = to;

            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomQuat

        Ani CustomQuatAndSet(Quaternion from, Quaternion to)
        {
            core.CheckAndSetTween(TweenType.CustomQuat);
            var tween = Tween_.FromType(TweenType.CustomQuat);
            tween.data.customQuat.from = from;
            tween.data.customQuat.to = to;
            _Stage().AddTween(tween);
            return this;
        }

#endregion

#region CustomCommon

        Ani CustomTypeGetter<V>(TweenType type, GetterCb<V> from, GetterCb<V> to)
        {
            core.CheckAndSetTween(type);

            _Stage().AddCustomTypeGetter(type, from, to);
            return this;
        }

        internal Ani Apply<V>(ApplyCb<V> cb)
        {
            ref var custom = ref StageLastTween().objs.custom;

            custom.SetApplyCb(cb);
            custom.isApply = true;

            return this;
        }

        internal Ani Setter<V>(SetterCb<V> cb)
        {
            ref var custom = ref StageLastTween().objs.custom;

            custom.SetSetterCb(cb);
            custom.isApply = false;

            return this;
        }

        // 这里强制要求是getter时也不能为，这样可以省掉内部每帧的一个判断：
        // void ThrowIfFromToNull(object from, object to, string method, TweenType? type = null)
        // {
        //     if (from == null || to == null)
        //         throw Log.NewArgumentNullException("from/to", $"Ani \"{name}\" 在添加 {(type.HasValue ? type : method)} 时，from 和 to 都不能为 null");
        // }

        void ThrowIfCallbackNull(object setter)
        {
            if (setter == null)
                throw Log.NewArgumentNullException(nameof(setter), $"Ani \"{name}\" 在调用 {core.lastTweenMethod} 时，setter参数不能为null");
        }

#endregion

#region CustomStrAdd

        Ani CustomStrAndSet(string target, bool add, string method)
        {
            core.CheckAndSetTween(add ? TweenType.CustomStrAdd : TweenType.CustomStrSub);
            CheckTargetOrGetterNull(target, method, nameof(target));

            _Stage().AddCustomStr(target, add);
            return this;
        }

        // 专门用来添加targetGetter的方法：
        Ani TargetGetterAndSet(TweenType type,  GetterCb<string> target)
        {
            core.CheckAndSetTween(type);

            _Stage().AddTargetGetter(type, target);
            return this;
        }

        static void CheckTargetOrGetterNull(object param, string method, string paramName)
        {
            if (param == null)
                throw Log.NewArgumentNullException(nameof(param), $"在添加 {method} 时，参数 {paramName} 不能为null");
        }

#endregion

#region CustomStrSet

        Ani CustomStrSetIntAndSet(int from, int to)
        {
            core.CheckAndSetTween(TweenType.TextSetInt);

            _Stage().AddTextSetInt(from, to, true);
            return this;
        }

        Ani CustomStrSetLongAndSet(long from, long to)
        {
            core.CheckAndSetTween(TweenType.TextSetLong);

            _Stage().AddTextSetLong(from, to, true);
            return this;
        }

        Ani CustomStrSetULongAndSet(ulong from, ulong to)
        {
            core.CheckAndSetTween(TweenType.TextSetULong);

            _Stage().AddTextSetULong(from, to, true);
            return this;
        }

        Ani CustomStrSetFloatAndSet(float from, float to)
        {
            core.CheckAndSetTween(TweenType.TextSetFloat);

            _Stage().AddTextSetFloat(from, to, true);
            return this;
        }

        Ani CustomStrSetDoubleAndSet(double from, double to)
        {
            core.CheckAndSetTween(TweenType.TextSetDouble);

            _Stage().AddTextSetDouble(from, to, true);
            return this;
        }

        Ani CustomStrSetDecimalAndSet(decimal from, decimal to)
        {
            core.CheckAndSetTween(TweenType.TextSetDecimal);

            _Stage().AddTextSetDecimal(from, to, true);
            return this;
        }

#endregion
    }

    internal delegate void CustomApply(ref CustomCtx ctx);
}