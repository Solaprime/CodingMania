using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     Given an integer array nums that may contain duplicates, return all possible subsets (the power set).

The solution set must not contain duplicate subsets. Return the solution in any order.

 

Example 1:

Input: nums = [1,2,2]
Output: [[],[1],[1,2],[1,2,2],[2],[2,2]]
Example 2:

Input: nums = [0]
Output: [[],[0]]
 

Constraints:

1 <= nums.length <= 10
-10 <= nums[i] <= 10
     */
    public class _90_SubSets2
    {
        /*
         That's 6 subsets, not 8. The two 2s are identical, so "the first 2" and "the second 2" make the same subset. 
        [1, 2] should appear once, not twice.
         */


        private List<IList<int>> result = new List<IList<int>>();
        private List<int> currrent = new List<int>();

        public IList<IList<int>> SubbSetWithoutDuplicated(int[] nums)
        {
            Array.Sort(nums);
            BackTrack(nums, 0);
            return result;
        }

        private void BackTrack(int[] nums, int start)
        {
            //Every path is a subset
            result.Add(new List<int>(currrent));

            for (int i = start; i < nums.Length; i++)
            {
                //dUPLICATE cHECK
                //cHECK IF SAME VALUE SO YOU CAN SKIP
                if (i > start && nums[i] == nums[i - 1])
                {
                    continue;
                }

                //Chose
                currrent.Add(nums[i]);
                //Explore
                BackTrack(nums, i + 1);
                //UnChoose
                currrent.RemoveAt(currrent.Count - 1);
            }

        }
    }
}
