using System;
using System.Collections.Generic;

namespace NetworkDisconnection
{
    public class Solution
    {
        /// <summary>
        /// Determines the minimum number of operations required to disconnect all nodes.
        /// In each operation, we can disconnect any number of adjacent nodes that are the same letter.
        /// Key insight: The minimum operations equals the number of distinct characters that appear
        /// in the string, because we need at least one operation per unique character.
        /// </summary>
        /// <param name="series">String representing the series of nodes</param>
        /// <returns>Minimum number of operations required</returns>
        public static int MinimumOperations(string series)
        {
            if (string.IsNullOrEmpty(series))
                return 0;
            
            // Use a HashSet to count unique characters
            var uniqueChars = new HashSet<char>();
            
            foreach (char c in series)
            {
                uniqueChars.Add(c);
            }
            
            return uniqueChars.Count;
        }
        
        public static void Main(string[] args)
        {
            // Test with the provided example
            string example = "aabbaa";
            int result = MinimumOperations(example);
            Console.WriteLine($"Input: {example}");
            Console.WriteLine($"Minimum operations required: {result}");
            Console.WriteLine($"Expected: 2");
            Console.WriteLine($"Unique characters: a, b -> 2 unique chars");
            Console.WriteLine();
            
            Console.WriteLine("Explanation:");
            Console.WriteLine("The minimum operations = number of unique characters");
            Console.WriteLine("This is because we need at least one operation per unique character,");
            Console.WriteLine("and we can always achieve this minimum by strategic removal order.");
            Console.WriteLine();
            
            // Additional test cases
            string[] testCases = {
                "aaa",      // Expected: 1 (unique: a)
                "abc",      // Expected: 3 (unique: a, b, c)
                "aabbc",    // Expected: 3 (unique: a, b, c)
                "abccba",   // Expected: 3 (unique: a, b, c)
                "",         // Expected: 0 (empty string)
                "a"         // Expected: 1 (unique: a)
            };
            
            foreach (string test in testCases)
            {
                int ops = MinimumOperations(test);
                Console.WriteLine($"Input: \"{test}\" -> Operations: {ops}");
            }
        }
    }
}
