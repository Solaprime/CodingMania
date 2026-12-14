using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     
     22. Generate Parentheses
Medium
Topics
premium lock icon
Companies
Given n pairs of parentheses, write a function to generate all combinations of well-formed parentheses.

 

Example 1:

Input: n = 3
Output: ["((()))","(()())","(())()","()(())","()()()"]
Example 2:

Input: n = 1
Output: ["()"]
 

Constraints:

1 <= n <= 8
     */
    public class _22_Generate_Parenthesis
    {
        private List<string> result = new List<string>();
        private StringBuilder current = new StringBuilder();

        public IList<string> GenerateParenthesis(int n)
        {
            BackTrack(0, 0, n);
            return result;
        }

        private void BackTrack(int open, int close, int n)
        {
            if (current.Length == 2 *n)
            {
                 result.Add(current.ToString());
                return;
            }

            if (open < n)
            {
                //Choice 1: add "("
                current.Append('(');
                BackTrack(open + 1, close, n);
                //undo
                current.Length--;
            }
            if (close < open)
            {
                //chice @; add ")"
                current.Append(')');
                BackTrack(open, close + 1, n);
                //Undo
                current.Length--;
            }
        }

    }
}
