using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     78. Subsets
Medium
Topics
premium lock icon
Companies
Given an integer array nums of unique elements, return all possible subsets (the power set).

The solution set must not contain duplicate subsets. Return the solution in any order.

 

Example 1:

Input: nums = [1,2,3]
Output: [[],[1],[2],[1,2],[3],[1,3],[2,3],[1,2,3]]
Example 2:

Input: nums = [0]
Output: [[],[0]]
 

Constraints:

1 <= nums.length <= 10
-10 <= nums[i] <= 10
All the numbers of nums are unique.
     */
    public class _78_SubSets
    {
        private List<IList<int>> result = new List<IList<int>>();

        private List<int> current = new List<int>();

        public IList<IList<int>> Subsets(int[] nums)
        {
            BackTrack(nums, 0);
            return result;
        }

        private void BackTrack(int[] nums, int index)
        {
            //Let say you are deciding about the 5th Number and thier is 5 ELEMENT IN THE ARRAY
            //THAT shows THE Flow is Complete
            if (index == nums.Length) //Decided about every  Number
            {
                //Save a copy of the cURRENT FLOW
                //Save a copy of thIS Subset
                result.Add(new List<int>(current));
                return;
            }
            /*
             This takes the Number,Explores Every subset that Inclides it, then
            Removes it agin, After the RemoveAt, the Curent is back to exactly what
            it was before this Choice
             */
            //Choice 1: Take nums[Index]
            current.Add(nums[index]); //Choose
            //this Explored Every Subset that does not include the Number, Because of the 
            //Undo above, current really does no
            BackTrack(nums, index + 1); //Explore
            current.RemoveAt(current.Count - 1); //UnChoose

            //Choice 2: Skip nums[Indesc]
            BackTrack(nums, index + 1); //Explore without it
        }


        /// <summary>
        /// Shorter Version and Genereal Solution
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="start"></param>
        private void BackTrack2(int[] nums, int start)
        {
            //Write down what I am Holding
            result.Add(new List<int>(current));  //Every part is a valid subset

            //For each Number i am allowed to add
            for (int i = start; i < nums.Length; i++)
            {
                current.Add(nums[i]);
                BackTrack2(nums, i + 1);
                //We need a way to Empty the List , THE current, So as you adding element
                //to the Current List you are also remoiving the Element You added
                //So this Line of code takes back the number the current call just added,
                //So the List is the sam as before thi Choice, ready for the loop to try the next 
                //number
                current.RemoveAt(current.Count - 1);
            }
        }

        /*
         Way 2: A picture of the rule "only numbers to the right"

Imagine ice cream toppings in a fixed row: 1, 2, 3. The rule is:

You may only add a topping that is to the right of the last topping you added.

Starting with an empty cup, here's every cup you can make:


 []          ← empty cup, nothing added yet
[1]         ← added 1
[1,2]       ← after 1, added 2 (to its right ✓)
[1,2,3]     ← after 2, added 3 ✓
[1,3]       ← after 1, skipped 2, added 3 ✓
[2]         ← started with 2
[2,3]       ← after 2, added 3 ✓
[3]         ← started with 3


/////////////////--------------
You can never make [2,1], because 1 is to the left of 2. 
        That's why every subset appears exactly once: 
        there's only one way to build each one, left to right.

         That rule is what start and i + 1 do in the code:

start = "the first position you're allowed to pick from";
Backtrack(nums, i + 1) = "the next helper can only pick from after position i."


Way 3: Start tiny with nums =[1]
        Backtrack(start = 0), current = []
│  save []
│  loop: i = 0 (0 < 1 ✓)
│     add 1 → current = [1]
│     Backtrack(start = 1)
│     │  save [1]
│     │  loop: i = 1 → 1 < 1 ✗ → loop doesn't run
│     │  (function ends)
│     remove 1 → current = []
│  loop: i = 1 → 1 < 1 ✗ → loop ends

         */
    }
}
