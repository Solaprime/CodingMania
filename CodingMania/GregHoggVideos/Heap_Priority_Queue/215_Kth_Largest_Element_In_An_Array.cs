using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.NewFolder1
{
    /*
     Code
Testcase
Test Result
Test Result
[215. Kth Largest Element in an Array](https://leetcode.com/problems/kth-largest-element-in-an-array/)
Medium
Topics
Companies
Given an integer array `nums` and an integer `k`, return the `kth` largest element in the array.
Note that it is the `kth` largest element in the sorted order, not the `kth` distinct element.
Can you solve it without sorting?
 
Example 1:

```
Input: nums = [3,2,1,5,6,4], k = 2
Output: 5
```

Example 2:

```
Input: nums = [3,2,3,1,2,4,5,5,6], k = 4
Output: 4
```

 
Constraints:

* `1 <= k <= nums.length <= 10⁵`
* `-10⁴ <= nums[i] <= 10⁴`
     */
    public class _215_Kth_Largest_Element_In_An_Array
    {
        /*
         
        Return the k-th largest value in the array. 
        "Not the k-th distinct element" means duplicates count separately.

[3,2,1,5,6,4], k = 2. Sorted from high to low: 6, 5, 4, 3, 2, 1. The 2nd largest is 5.
[3,2,3,1,2,4,5,5,6], k = 4. 
        Sorted from high to low: 6, 5, 5, 4, 3, 3, 2, 2, 1. 
        The 4th largest is 4. Both 5s count, so 4 is 4th and not 3rd.
         */


        /// <summary>
        /// this solution is O(NLOGN) and it correct, but the problem ask us to do better
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public int FindKthLargest_Using_Sort(int[] nums, int k)
        {
            Array.Sort(nums); //ascending
            //So the K-th largest is at lenght-k
            return nums[nums.Length - k]; //kth from the End
        }

        /// <summary>
        /// This Solution is  Similar to the 703 Solutioon, o(n log k) time and O(k) space, when K is small, 
        /// this is mush faster, the one tp use cause the Solution using Heap
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public int FindKthLargest_Min_Heap_Size_K(int[] nums, int k)
        {
            var minHeap = new PriorityQueue<int, int>();

            foreach (int num in nums)
            {
                minHeap.Enqueue(num, num);

                if (minHeap.Count > k)
                {
                    minHeap.Dequeue(); //rEMOVE the Smallest, Keeping only the Top  k
                }
            }
            //So the top element will always br at the tep 
            return minHeap.Peek();  // Smallest of the top k = k-th Largest
        }


        /// <summary>
        /// This is a QuickSelect 
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public int FindKthLargest_Using_Quick_Select(int[] nums, int k)
        {
            //the k-th largest is the value that would sit at index target= n-k. if the array were
            //sorted in ascending order. you dont need the whole array sorted, only 
            //that one position Correct
            // the flow is
            // - Pick a pivot value
            // - partition the array into three groups; values samller than the pivot, values equalt to it ,and values larger than it
            //Now you know Exactly which positios the Pivot occupies in sorted order
            //-If target fails inside the equal group, the pivot is the answer
            //if target is in the "smaller" part, repeat on that part only
            //if it is in the larger part, repeat on that part only
            //Each round throws away the part the can not contain the answer,



            int target = nums.Length - k;
            int lo = 0;
            int hi = nums.Length - 1;

            var random = new Random();

            while (true)
            {
                //Random pivot from [lo...hi]
                int pivot = nums[random.Next(lo, hi + 1)];

                //three-way partitition of nums[lo..hi]
                //   [lo .. lt-1]  < pivot
                //   [lt .. gt]    == pivot
                //   [gt+1 .. hi]  > pivot

                int lt = lo, i = lo, gt = hi;
                while (i <= gt)
                {
                    if (nums[i] < pivot)
                    {
                        (nums[lt], nums[i]) = (nums[i], nums[lt]);
                        lt++;
                        i++;
                    }

                    else if (nums[i] > pivot)
                    {

                        (nums[i], nums[gt]) = (nums[gt], nums[i]);
                        //  // don't move i: the swapped-in value is unchecked
                        gt--;
                    }

                    else
                    {
                        i++;
                    }
                }

                if (target < lt) hi = lt - 1;  // answer is in the "smaller" part
                else if (target > gt) lo = gt + 1;  // answer is in the "larger" part
                else return pivot; // target is inside the "equal" block
            }

        }


        /// <summary>
        /// Using the Couting and The ConstraintFlow
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public int FindKthLargest_UsingConstraint(int[] nums, int k)
        {
            /*
             the constraint say every value is between -10
             */
            //shift -10000..10000 to 0...20000
            const int offset = 10000;
            int[] count = new int[20001];

            foreach (int num in nums)
            {
                count[num + offset]++;
            }

            int remaining = k;
            //Walk from the largect Value  down
            for (int v = 20000; v >= 0; v--)
            {
                remaining -= count[v];
                if (remaining <= 0)
                {
                    //ahift back to the real value
                    return v - offset;
                }
            }

            //never reached, because k<= n
            return -1;
        }
    }
}
