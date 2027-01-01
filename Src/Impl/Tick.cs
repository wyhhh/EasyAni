namespace EasyAniLib
{
    partial struct Ani
    {

        static Ani TickImpl<T>(AniAction<T> update, T arg, float time)
        {
            var tick = OneShot(time).OnPlaying(update, arg).Play();
            
#if UNITY_EDITOR
            tick.name = GetTickName(time);
#endif

            return tick;
        }

        static string GetTickName(float time) => $"*Tick({(time == float .MaxValue ? "Infinite":time)})";
        
        static Ani TickImpl(AniAction update, object arg, float time)
        {
            var tick = OneShot(time).OnPlaying(update, arg).Play();
            
#if UNITY_EDITOR
            tick.name = GetTickName(time);
#endif

            return tick;
        }
    }
}