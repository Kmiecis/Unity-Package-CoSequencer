using UnityEngine;

namespace Common.Coroutines
{
    public static class CoSegmentExtensions
    {
        public static Coroutine Start(this ICoSegment self, MonoBehaviour target)
        {
            return self != null ? target.StartCoroutine(self.Build()) : null;
        }

        public static Coroutine SafeStart(this ICoSegment self, MonoBehaviour target)
        {
            if (target.gameObject.activeInHierarchy)
            {
                return Start(self, target);
            }
            return null;
        }
    }
}
