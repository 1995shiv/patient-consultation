using System;

namespace NetworkDisconnector
{
    public static class Solver
    {
        /// <summary>
        /// Computes the minimum number of operations required to disconnect all nodes in the given series.
        /// In one operation you can remove a contiguous block of identical letters. After removal, the two
        /// remaining parts join together which may create new larger blocks with the same letter at the ends.
        /// </summary>
        public static int MinOperations(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;

            int n = s.Length;
            var dp = new int[n, n];

            // Base case: a single character needs one operation.
            for (int i = 0; i < n; i++)
            {
                dp[i, i] = 1;
            }

            // Consider all substring lengths from 2 to n.
            for (int len = 2; len <= n; len++)
            {
                for (int l = 0; l + len - 1 < n; l++)
                {
                    int r = l + len - 1;

                    // Default: remove s[l] alone, then solve the rest.
                    dp[l, r] = dp[l + 1, r] + 1;

                    // Try to merge s[l] with a matching character inside (l, r].
                    for (int k = l + 1; k <= r; k++)
                    {
                        if (s[k] == s[l])
                        {
                            int inner = (k == l + 1) ? 0 : dp[l + 1, k - 1];
                            dp[l, r] = Math.Min(dp[l, r], inner + dp[k, r]);
                        }
                    }
                }
            }

            return dp[0, n - 1];
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Write("Enter series: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            int result = Solver.MinOperations(input);
            Console.WriteLine($"Minimum operations: {result}");
        }
    }
}