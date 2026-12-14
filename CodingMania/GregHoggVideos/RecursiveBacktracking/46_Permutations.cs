using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     46. Permutations
Medium
Topics
premium lock icon
Companies
Given an array nums of distinct integers, return all the possible permutations. You can return the answer in any order.

 

Example 1:

Input: nums = [1,2,3]
Output: [[1,2,3],[1,3,2],[2,1,3],[2,3,1],[3,1,2],[3,2,1]]
Example 2:

Input: nums = [0,1]
Output: [[0,1],[1,0]]
Example 3:

Input: nums = [1]
Output: [[1]]
 

Constraints:

1 <= nums.length <= 6
-10 <= nums[i] <= 10
All the integers of nums are unique.
     */
    public class _46_Permutations
    {
        private List<IList<int>> result = new List<IList<int>>();
        //The chairs filled so far
        private  List<int> current = new List<int>();
        //The Checklist: Who is seated
        private bool[] used;

        public IList<IList<int>> permute(int[] nums)
        {
            //Set Evrtyhing to false By Default 
            used = new bool[nums.Length];
            BackTrack(nums);
            return result;
        }

        private void BackTrack(int[] nums)
        {
            //You anly saved when the CurrentCount has the same Length 
            // 3,2,1. 1,2,3 is can be forrmed from 1,2,3 so every Possieble Combination must be the
            //same Length
            if (current.Count ==  nums.Length)
            {
                result.Add(new List<int>(current));
                return;
            }


            //Try every possible Combination
            for (int i = 0; i < nums.Length; i++)
            {
                //already in this ordering 
                if (used[i])
                {
                    continue;
                }

                //choose,this Means this Index has been selected
                used[i] = true;
                current.Add(nums[i]);

                //Fill the Remaining Chairs
                BackTrack(nums);  //Explore

                //UnChoose
                current.RemoveAt(current.Count - 1);
                used[i] = false;
            }
        }




        /*
         Example [1,2.3]
Solutution
 [1, 2, 3]
[1, 3, 2]
[2, 1, 3]
[2, 3, 1]
[3, 1, 2]
[3, 2, 1]

there are 6 ordering. Each one uses all three Numbers, Exactly once only the oRDER 
        DIFFERE

         
        at the top we have 3 choiice, then 2, then 1, giving 3 *2*1 =6;
                           []
           1 /          2 |          \ 3
          [1]            [2]            [3]
        2/   \3        1/   \3        1/   \2
     [1,2]  [1,3]   [2,1]  [2,3]   [3,1]  [3,2]
       |      |       |      |       |      |
    [1,2,3][1,3,2][2,1,3][2,3,1][3,1,2][3,2,1]




        How this differs from Subsets
	                                         Subsets	                        Permutations
Does each answer use all the numbers?    	no, any amount        	      yes, all of them
Are [1, 2] and [2, 1] different answers?	no, the same subset	yes,      different orders
What stops repeats?	start:               only pick numbers to the right	        used: only pick numbers not already picked
When is an answer saved?	                 every call	                 only when the list is full
         
        The most important row is the third one. 
        In Subsets you could never go back to a number on the left, 
        
        so [2, 1] was impossible. In Permutations, [2, 1] is a valid answer, 
        so after picking 2 you must be allowed to pick 1. 
        That means the "only to the right" rule can't be used, 
        so you need a different way to stop the same number being picked twice:
        the used array.


        An analogy: seating people in chairs

You have 3 people (1, 2 and 3) and 3 chairs in a row. A permutation is one way of seating everyone.

You seat people one chair at a time:

Chair 1: anyone can sit here, so there are 3 options.
Chair 2: anyone who isn't already seated, so 2 options.
Chair 3: the one person left, so 1 option.

To know who's still available, you keep a checklist of who's already sitting. That checklist is the used array.

When everyone is seated, you take a photo (save the ordering). Then the last person stands up and you try someone else in that chair. Standing up is the undo step: the person leaves the chair and gets unticked on the checklist.
         
         */



        public void BackTrackWithExplanation(int[] nums, int start, string indent)
        {
            Console.WriteLine($"{indent}save [{string.Join(",", current)}]");

            for (int i = start; i < nums.Length; i++)
            {
                current.Add(nums[i]);
                Console.WriteLine($"{indent}choose {nums[i]} → [{string.Join(",", current)}]");

                BackTrackWithExplanation(nums, i + 1, indent + "    ");

                current.RemoveAt(current.Count - 1);
                Console.WriteLine($"{indent}undo {nums[i]}   → [{string.Join(",", current)}]");
            }
        }
    }

}

/*
 
 public class PermuteDemo
{
    private static List<int> current = new List<int>();
    private static bool[] used;

    private static void Backtrack(int[] nums, string indent)
    {
        if (current.Count == nums.Length)
        {
            Console.WriteLine($"{indent}SAVE [{string.Join(",", current)}]");
            return;
        }

        for (int i = 0; i < nums.Length; i++)
        {
            if (used[i])
            {
                Console.WriteLine($"{indent}skip {nums[i]} (already used)");
                continue;
            }

            used[i] = true;
            current.Add(nums[i]);
            Console.WriteLine($"{indent}choose {nums[i]} → [{string.Join(",", current)}]");

            Backtrack(nums, indent + "    ");

            current.RemoveAt(current.Count - 1);
            used[i] = false;
            Console.WriteLine($"{indent}undo {nums[i]}   → [{string.Join(",", current)}]");
        }
    }

    public static void Run()
    {
        int[] nums = { 1, 2, 3 };
        used = new bool[nums.Length];
        Backtrack(nums, "");
    }
}
 */