using System;
using System.Collections.Generic;

namespace NetworkDisconnection
{
    public class Solution
    {
        /// <summary>
        /// Determines the minimum number of operations required to disconnect all nodes.
        /// In each operation, we can disconnect any number of adjacent nodes that are the same letter.
        /// 
        /// Key insight: The minimum operations equals the number of distinct characters that appear
        /// in the string, because we need at least one operation per unique character and we can
        /// always achieve this minimum by strategically choosing the order of removal.
        /// 
        /// Example: "aabbaa"
        /// - Unique characters: 'a' and 'b' (2 unique characters)
        /// - Minimum operations: 2
        /// - Strategy: Remove 'bb' first → "aa" + "aa" = "aaaa", then remove "aaaa"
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
    }
}