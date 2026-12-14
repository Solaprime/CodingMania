using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     77. Combinations
Medium
Topics
premium lock icon
Companies
Given two integers n and k, return all possible combinations of k numbers chosen from the range [1, n].

You may return the answer in any order.

 

Example 1:

Input: n = 4, k = 2
Output: [[1,2],[1,3],[1,4],[2,3],[2,4],[3,4]]
Explanation: There are 4 choose 2 = 6 total combinations.
Note that combinations are unordered, i.e., [1,2] and [2,1] are considered to be the same combination.
Example 2:

Input: n = 1, k = 1
Output: [[1]]
Explanation: There is 1 choose 1 = 1 total combination.
 

Constraints:

1 <= n <= 20
1 <= k <= n
     */
    public class _77_Combinations
    {
        /*
         This is the LOOP-STYLE subset with one extra rule: only lists of exactly szie k 
        count
        Example 1: n = 4, k = 2

Pick 2 numbers from 1, 2, 3, 4:
        [1,2]  [1,3]  [1,4]
[2,3]  [2,4] [3,4]
         */


        public List<IList<int>> result = new List<IList<int>>();
        private List<int> current = new List<int>();


        public IList<IList<int>> Combine(int n, int k)
        {
            //Note the Numbers start at 1
            BackTrack(1, n, k);
            return result;  
        }

        private void BackTrack(int start, int n, int  k)
        {
            if (current.Count ==k)
            {
                result.Add(new List<int>(current));
                return;
            }
            //Optimization you can change 
            // orfor (int i = start; i <= n - (k - current.Count) + 1; i++)
            //Usignt the Solutiin above when we get to 4, will iteratae and Perfrome operation
            //but since 4 can not producce two index, Nothing is saved into result, but 
            //we created a redundant Iteration, Operation hence the need for the optimization
            for (int i = start; i <= n; i++)
            {
                current.Add(i);
                BackTrack(i + 1, n, k);
                current.RemoveAt(current.Count - 1);
            }
        }

        /*
                      A: []
          +1 /       +2 |        +3 \        \ +4
          [1]          [2]          [3]       [4]  ← dead end
     +2 / +3| \ +4   +3 / \ +4       | +4
   [1,2] [1,3] [1,4] [2,3] [2,4]   [3,4]
         
         */
    }

}
