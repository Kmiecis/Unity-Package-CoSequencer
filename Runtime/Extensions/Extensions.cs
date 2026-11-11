using System.Collections;

namespace Common.Coroutines
{
    internal static class Extensions
    {
        #region List
        public static T FindAnyOfType<T>(this IList self)
        {
            if (self != null)
            {
                foreach (var item in self)
                {
                    if (item is T casted)
                    {
                        return casted;
                    }
                }
            }
            return default;
        }
        #endregion
    }
}