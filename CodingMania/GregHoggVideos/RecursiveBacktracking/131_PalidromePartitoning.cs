using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     131. Palindrome Partitioning
Medium
Topics
premium lock icon
Companies
Given a string s, partition s such that every substring of the partition is a palindrome. Return all possible palindrome partitioning of s.

 

Example 1:

Input: s = "aab"
Output: [["a","a","b"],["aa","b"]]
Example 2:

Input: s = "a"
Output: [["a"]]
 

Constraints:

1 <= s.length <= 16
s contains only lowercase English letters.
     
     */
    public class _131_PalidromePartitoning
    {

        private List<IList<string>> result = new List<IList<string>>();

        private List<string> current = new List<string>();

        public IList<IList<string>>  Partition(string s)
        {
            Backtrack(s, 0);
            return result;
        }

        private void Backtrack(string s, int start)
        {
            //The Whole string has ben Caugth
            if (start == s.Length)
            {
                result.Add(new List<string>(current));
                return;
            }

            //The next piece is s[start..end]
            for (int end=start; end < s.Length; end++)
            {
                //Not  A palindrome, So skip this Cut
                if (!IsPalindrome(s, start, end))
                {
                    continue;
                }

                current.Add(s.Substring(start, end-start +1));
                Backtrack(s, end+1);
                current.RemoveAt(current.Count-1);
            }
        }

        private bool IsPalindrome(string s, int left, int right)
        {
            while (left < right)
            {
                if (s[left] != s[right])
                {
                    return false;
                }
                left++;
                right--;
            }

            return true;
        }
    }
}
