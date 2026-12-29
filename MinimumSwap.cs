using System;
using System.Linq;

class Solution
{
    public int MinimumSwaps(int[] arr)
    {
        int n = arr.Length;
        bool[] visited = new bool[n];

        // Pair each value with its original index, then sort
        var sorted = arr.Select((val, idx) => new { val, idx })
                        .OrderBy(x => x.val)
                        .ToArray();

        int swaps = 0;

        for (int i = 0; i < n; i++)
        {
            // If already visited or already in correct place
            if (visited[i] || sorted[i].idx == i)
                continue;

            int cycleSize = 0;
            int j = i;

            // Traverse the cycle
            while (!visited[j])
            {
                visited[j] = true;
                j = sorted[j].idx;
                cycleSize++;
            }

            if (cycleSize > 0)
                swaps += (cycleSize - 1);
        }

        return swaps;
    }

    static void Main()
    {
        Solution sol = new Solution();

        Console.WriteLine(sol.MinimumSwaps(new int[] {4,3,2,1})); // Output: 2
        Console.WriteLine(sol.MinimumSwaps(new int[] {2,3,4,1,5})); // Output: 3
        Console.WriteLine(sol.MinimumSwaps(new int[] {1,3,5,2,4,6,7})); // Output: 3
    }
}
