using UnityEngine;
using UnityEngine.Audio;

namespace EasyAniLib
{
    partial struct Ani
    {
#region AudioSource

        /// <summary>
        /// 底层实现：<see cref="CustomFloat(float, float)"/>
        /// 支持 AudioSource 的 Volume 插值。
        /// </summary>
        /// <param name="audio">目标 AudioSource。</param>
        /// <param name="from">起始 Volume。</param>
        /// <param name="to">目标 Volume。</param>
        public Ani Volume(AudioSource audio, float from, float to) => cantCompile ? LogCantCompile(nameof(Volume)) : VolumeAndSet(audio, from, to);

        /// <summary>
        /// 底层实现：<see cref="CustomFloat(float, float)"/>
        /// 支持 AudioSource 的 Pitch 插值。
        /// </summary>
        /// <param name="audio">目标 AudioSource。</param>
        /// <param name="from">起始 Pitch。</param>
        /// <param name="to">目标 Pitch。</param>
        public Ani Pitch(AudioSource audio, float from, float to) => cantCompile ? LogCantCompile(nameof(Pitch)) : PitchAndSet(audio, from, to);

#endregion

#region AudioMixer

        /// <summary>
        /// 底层实现：<see cref="CustomFloat(float, float)"/>
        /// 支持 AudioMixer 的 Exposed Float 插值。
        /// 需要先在 AudioMixerGroup 中手动暴露对应 float。
        /// </summary>
        /// <param name="mixer">目标 AudioMixer。</param>
        /// <param name="floatName">暴露的 float 名称。</param>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        public Ani SetFloat(AudioMixer mixer, string floatName, float from, float to) => cantCompile ? LogCantCompile(nameof(SetFloat)) : SetFloatAndSet(mixer, floatName, from, to);

        /// <summary>
        /// 支持 AudioMixer 的 Exposed Float 插值，from 自动读取当前值。
        /// </summary>
        /// <param name="mixer">目标 AudioMixer。</param>
        /// <param name="floatName">暴露的 float 名称。</param>
        /// <param name="to">目标值。</param>
        public Ani SetFloat(AudioMixer mixer, string floatName, float to) => cantCompile ? LogCantCompile(nameof(SetFloat)) : SetFloatToAndSet(mixer, floatName, to);

#endregion
    }

    partial class Tween
    {
#region AudioSource

        /// <summary>自动播放的 AudioSource Volume 插值。</summary>
        /// <param name="audio">目标 AudioSource。</param>
        /// <param name="from">起始 Volume。</param>
        /// <param name="to">目标 Volume。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOVolume(this AudioSource audio, float from, float to, float time = 1)
            => Ani.TweenSet(time).Volume(audio, from, to).PlayTweenLike();

        /// <summary>自动播放的 GameObject AudioSource Volume 插值。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始 Volume。</param>
        /// <param name="to">目标 Volume。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOVolume(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<AudioSource>(nameof(DOVolume)).DOVolume(from, to, time);

        /// <summary>自动播放的 MonoBehaviour AudioSource Volume 插值。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="from">起始 Volume。</param>
        /// <param name="to">目标 Volume。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOVolume(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOVolume(from, to, time);

        /// <summary>自动播放的 AudioSource Pitch 插值。</summary>
        /// <param name="audio">目标 AudioSource。</param>
        /// <param name="from">起始 Pitch。</param>
        /// <param name="to">目标 Pitch。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOPitch(this AudioSource audio, float from, float to, float time = 1)
            => Ani.TweenSet(time).Pitch(audio, from, to).PlayTweenLike();

        /// <summary>自动播放的 GameObject AudioSource Pitch 插值。</summary>
        /// <param name="go">目标 GameObject。</param>
        /// <param name="from">起始 Pitch。</param>
        /// <param name="to">目标 Pitch。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOPitch(this GameObject go, float from, float to, float time = 1)
            => go.GetCompo<AudioSource>(nameof(DOPitch)).DOPitch(from, to, time);

        /// <summary>自动播放的 MonoBehaviour AudioSource Pitch 插值。</summary>
        /// <param name="mb">目标 MonoBehaviour。</param>
        /// <param name="from">起始 Pitch。</param>
        /// <param name="to">目标 Pitch。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOPitch(this MonoBehaviour mb, float from, float to, float time = 1)
            => mb.gameObject.DOPitch(from, to, time);

#endregion

#region AudioMixer

        /// <summary>自动播放的 AudioMixer Exposed Float 插值（from → to）。</summary>
        /// <param name="mixer">目标 AudioMixer。</param>
        /// <param name="floatName">Exposed 参数名。</param>
        /// <param name="from">起始值。</param>
        /// <param name="to">目标值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOSetFloat(this AudioMixer mixer, string floatName, float from, float to, float time = 1)
            => Ani.TweenSet(time).SetFloat(mixer, floatName, from, to).PlayTweenLike();

        /// <summary>自动播放的 AudioMixer Exposed Float 插值（当前 → to）。</summary>
        /// <param name="mixer">目标 AudioMixer。</param>
        /// <param name="floatName">Exposed 参数名。</param>
        /// <param name="to">目标值。</param>
        /// <param name="time">持续时间（秒）。默认 1。</param>
        public static Ani DOSetFloat(this AudioMixer mixer, string floatName, float to, float time = 1)
            => Ani.TweenSet(time).SetFloat(mixer, floatName, to).PlayTweenLike();

#endregion
    }
}