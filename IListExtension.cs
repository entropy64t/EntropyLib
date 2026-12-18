using System;
using System.Collections.Generic;
using System.Text;

namespace EntropyLib;

public static class IListExtension
{
    /// <summary>
    /// Returns the index of first element not less than key
    /// </summary>
    public static int LowerBound<T>(this IList<T> list, T key) where T : IComparable<T>
    {
        int begin = 0, end = list.Count;

        while (begin != end)
        {
            int mid = (begin + end) / 2;
            if (list[mid].CompareTo(key) >= 0) end = mid;
            else begin = mid + 1;
        }

        return begin;
    }
}
