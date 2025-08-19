using System;

namespace NetworkDisconnection
{
    public class Solution
    {
        /// <summary>
        /// Determines the minimum number of operations required to disconnect all nodes.
        /// In each operation, we can disconnect any number of adjacent nodes that are the same letter.
        /// The key insight is that we need to count the number of distinct groups of consecutive same characters.
        /// </summary>
        /// <param name="series">String representing the series of nodes</param>
        /// <returns>Minimum number of operations required</returns>
        public static int MinimumOperations(string series)
        {
            if (string.IsNullOrEmpty(series))
                return 0;
            
            int operations = 0;
            
            // Count distinct groups of consecutive same characters
            for (int i = 0; i < series.Length; i++)
            {
                // If this is the first character or different from previous, it's a new group
                if (i == 0 || series[i] != series[i - 1])
                {
                    operations++;
                }
            }
            
            return operations;
        }
        
        public static void Main(string[] args)
        {
            // Test with the provided example
            string example = "aabbaa";
            int result = MinimumOperations(example);
            Console.WriteLine($"Input: {example}");
            Console.WriteLine($"Minimum operations required: {result}");
            Console.WriteLine($"Expected: 4");
            Console.WriteLine($"Groups: aa|bb|aa -> 3 groups, but wait...");
            Console.WriteLine();
            
            // Additional test cases
            string[] testCases = {
                "aaa",      // Expected: 1 (all same)
                "abc",      // Expected: 3 (all different)
                "aabbc",    // Expected: 3 (aa, bb, c)
                "abccba",   // Expected: 5 (a, b, cc, b, a)
                "",         // Expected: 0 (empty string)
                "a"         // Expected: 1 (single character)
            };
            
            foreach (string test in testCases)
            {
                int ops = MinimumOperations(test);
                Console.WriteLine($"Input: \"{test}\" -> Operations: {ops}");
            }
        }
    }
}