using System;
using System.Collections.Generic;

class Solution
{
    public long CountTriplets(List<long> arr, long r)
    {
        var left = new Dictionary<long, long>();
        var right = new Dictionary<long, long>();

        // Right map initialize
        foreach (var v in arr)
        {
            if (!right.ContainsKey(v)) right[v] = 0;
            right[v]++;
        }

        long count = 0;

        foreach (var v in arr)
        {
            right[v]--; // current element

            if (v % r == 0)
            {
                long prev = v / r;
                long next = v * r;

                if (left.ContainsKey(prev) && right.ContainsKey(next))
                {
                    count += left[prev] * right[next];
                }
            }

            if (!left.ContainsKey(v)) left[v] = 0;
            left[v]++;
        }

        return count;
    }

    static void Main()
    {
        Solution sol = new Solution();
        var arr = new List<long>{1,2,2,4};
        Console.WriteLine(sol.CountTriplets(arr, 2)); // Output: 2
    }
}
