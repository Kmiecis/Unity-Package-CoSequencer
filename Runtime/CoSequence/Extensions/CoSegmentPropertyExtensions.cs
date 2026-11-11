using System.Collections.Generic;

namespace Common.Coroutines
{
    public static class CoSegmentPropertyExtensions
    {
        public static IEnumerator<float> GetTimer(this ICoSegmentProperty[] self)
        {
            var timer = self.FindAnyOfType<ICoTimerProperty>();
            if (timer != null)
            {
                var easer = self.FindAnyOfType<ICoEaserProperty>();
                if (easer != null)
                {
                    return easer.Ease(timer.GetTimer());
                }
                return Yield.Into(timer.GetTimer(), Easers.InOutSine);
            }
            return Yield.Value(1.0f);
        }
    }
}
