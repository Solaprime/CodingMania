using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     40. Combination Sum II
Medium
Topics
premium lock icon
Companies
Given a collection of candidate numbers (candidates) and a target number (target), find all unique combinations in candidates where the candidate numbers sum to target.

Each number in candidates may only be used once in the combination.

Note: The solution set must not contain duplicate combinations.

 

Example 1:

Input: candidates = [10,1,2,7,6,1,5], target = 8
Output: 
[
[1,1,6],
[1,2,5],
[1,7],
[2,6]
]
Example 2:

Input: candidates = [2,5,2,1,2], target = 5
Output: 
[
[1,2,2],
[5]
]
 

Constraints:

1 <= candidates.length <= 100
1 <= candidates[i] <= 50
1 <= target <= 30
     
     */
    public class _40_CombinationSum2
    {
        private List<IList<int>> result = new List<IList<int>>();
        private List<int> current = new List<int>();

        public IList<IList<int>> CombinationSume2(int[] candidates, int target)
        {
            Array.Sort(candidates);                     // duplicates side by side; smallest first
            Backtrack(candidates, 0, target);
            return result;
        }

        private void Backtrack(int[] candidates, int start, int remaining)
        {
            if (remaining == 0)
            {
                result.Add(new List<int>(current));
                return;
            }

            for (int i = start; i < candidates.Length; i++)
            {
                if (i > start && candidates[i] == candidates[i - 1])
                    continue;                           // same value already tried at this level

                if (candidates[i] > remaining)
                    break;                              // this and everything after are too big

                current.Add(candidates[i]);                                // choose
                Backtrack(candidates, i + 1, remaining - candidates[i]);   // explore: i + 1, no reuse
                current.RemoveAt(current.Count - 1);                       // unchoose
            }
        }
    }
}
