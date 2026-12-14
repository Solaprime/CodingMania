using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.NewFolder1
{
    /*
     347. Top K Frequent Elements
Medium
Topics
premium lock icon
Companies
Given an integer array nums and an integer k, return the k most frequent elements. You may return the answer in any order.

 

Example 1:

Input: nums = [1,1,1,2,2,3], k = 2

Output: [1,2]

Example 2:

Input: nums = [1], k = 1

Output: [1]

Example 3:

Input: nums = [1,2,1,2,1,2,3,1,3,2], k = 2

Output: [1,2]

 

Constraints:

1 <= nums.length <= 105
-104 <= nums[i] <= 104
k is in the range [1, the number of unique elements in the array].
It is guaranteed that the answer is unique.
 

Follow up: Your algorithm's time complexity must be better than O(n log n), where n is the array's size.
     
     */
    public class _347_Top_K_Frequent_Elements
    {
        /*
         Return the K values that appear the Most often in the array.
        [1,1,1,2,2,3], k = 2
 Value	Appears
1	3 times
2	2 times
3	1 time

        so the most frequest are 1 and 2, so the output is [1,2]

        Example 3: [1,2,1,2,1,2,3,1,3,2], k = 2
        1 appears 4 times, 2 appears 4 times, and 3 appears 2 times. The output is [1,2].
         */

        /// <summary>
        /// Using  Min_Heap of Size K solutiom
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="k"></param>
        /// <returns></returns>

        public int[] TopKFrequent(int[] nums, int k)
        {
            //Count 
            /*
             GetValueOrDefault(num) returns the current count, or 0 if num hasn't been seen yet.
            It saves you writing an if (!count.ContainsKey(num)) 
            check, like the one in your Group Anagrams solution.
             if (!count.ContainsKey(num))
             */
            var count = new Dictionary<int, int>();
            foreach (int num in nums)
            {
                //So if we are yet to see a value, we return 0, then 0 +1
                count[num] = count.GetValueOrDefault(num) +1;
            }

            //Min-Heap: element =the value, prioity =its Frequecny

            var minHeap = new PriorityQueue<int, int>();
            foreach(var kv in count)
            {
                minHeap.Enqueue(kv.Key, kv.Value);

                if (minHeap.Count > k)
                {
                    //Remove the least Frequent
                    minHeap.Dequeue();
                }
            }

            //3 Collect what is left
            //Build the Resultint

            int[] result = new int[k];
            for (int i = 0; i < k; i++)
            {
                result[i] = minHeap.Dequeue();
            }

            return result; 
        }

        /// <summary>
        /// Using bucket Sort
        /// </summary>
        /// <param name="nums"></param>
        /// <param name="k"></param>
        /// <returns></returns>
        public int[] TopKFrequent_BucketSort(int[] nums, int k)
        {
            // 1. Count
            var count = new Dictionary<int, int>();
            foreach (int num in nums)
                count[num] = count.GetValueOrDefault(num) + 1;

            // 2. Buckets: buckets[f] holds every value that appears exactly f times
            var buckets = new List<int>[nums.Length + 1];
            foreach (var kv in count)
            {
                int freq = kv.Value;
                if (buckets[freq] == null)
                    buckets[freq] = new List<int>();
                buckets[freq].Add(kv.Key);
            }

            // 3. Walk from the highest frequency down, collecting k values
            var result = new List<int>();
            for (int freq = nums.Length; freq >= 1; freq--)
            {
                if (buckets[freq] == null) continue;

                foreach (int num in buckets[freq])
                {
                    result.Add(num);
                    if (result.Count == k)
                        return result.ToArray();
                }
            }

            return result.ToArray();   // never reached, because k <= number of distinct values
        }
    }
}
