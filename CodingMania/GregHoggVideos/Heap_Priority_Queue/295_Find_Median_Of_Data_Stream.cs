using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.NewFolder1
{
    /*
     295. Find Median from Data Stream
Hard
Topics
premium lock icon
Companies
The median is the middle value in an ordered integer list. If the size of the list is even, there is no middle value, and the median is the mean of the two middle values.

For example, for arr = [2,3,4], the median is 3.
For example, for arr = [2,3], the median is (2 + 3) / 2 = 2.5.
Implement the MedianFinder class:

MedianFinder() initializes the MedianFinder object.
void addNum(int num) adds the integer num from the data stream to the data structure.
double findMedian() returns the median of all elements so far. Answers within 10-5 of the actual answer will be accepted.
 

Example 1:

Input
["MedianFinder", "addNum", "addNum", "findMedian", "addNum", "findMedian"]
[[], [1], [2], [], [3], []]
Output
[null, null, null, 1.5, null, 2.0]

Explanation
MedianFinder medianFinder = new MedianFinder();
medianFinder.addNum(1);    // arr = [1]
medianFinder.addNum(2);    // arr = [1, 2]
medianFinder.findMedian(); // return 1.5 (i.e., (1 + 2) / 2)
medianFinder.addNum(3);    // arr[1, 2, 3]
medianFinder.findMedian(); // return 2.0
 

Constraints:

-105 <= num <= 105
There will be at least one element in the data structure before calling findMedian.
At most 5 * 104 calls will be made to addNum and findMedian.
 

Follow up:

If all integer numbers from the stream are in the range [0, 100], how would you optimize your solution?
If 99% of all integer numbers from the stream are in the range [0, 100], how would you optimize your solution?
     */
    internal class _295_Find_Median_Of_Data_Stream
    {
    }

    public class MedianFinder
    {
        private PriorityQueue<int, int> small;   // max-heap: lower half
        private PriorityQueue<int, int> large;   // min-heap: upper half

        public MedianFinder()
        {
            small = new PriorityQueue<int, int>(
                Comparer<int>.Create((a, b) => b.CompareTo(a)));
            large = new PriorityQueue<int, int>();
        }

        public void AddNum(int num)
        {
            // 1. Always enter through the lower half
            small.Enqueue(num, num);

            // 2. Pass the largest of the lower half up to the upper half
            int moved = small.Dequeue();
            large.Enqueue(moved, moved);

            // 3. If the upper half got too big, send its smallest back down
            if (large.Count > small.Count)
            {
                int back = large.Dequeue();
                small.Enqueue(back, back);
            }
        }

        public double FindMedian()
        {
            if (small.Count > large.Count)
                return small.Peek();                       // odd: the extra one is the middle

            return (small.Peek() + large.Peek()) / 2.0;    // even: average the two middles
        }
    }

    /*Follow Up Question
     
     The follow-up questions
1. "All numbers are in the range [0, 100]"

With only 101 possible values, you don't need heaps at all. 
      Count how many times each value appears, the same counting idea as Group Anagrams, 
    the counting approach to 215, and the buckets in 347:
        */

    public class FollowuPQuestion
    {
        private int[] count = new int[101];
        private int total = 0;

        public void AddNum(int num)
        {
            count[num]++;
            total++;
        }

        public double FindMedian()
        {
            // Find the value at a given position in sorted order (0-indexed)
            int ValueAt(int position)
            {
                int seen = 0;
                for (int v = 0; v <= 100; v++)
                {
                    seen += count[v];
                    if (seen > position) return v;
                }
                return -1;   // never reached
            }

            if (total % 2 == 1)
                return ValueAt(total / 2);

            return (ValueAt(total / 2 - 1) + ValueAt(total / 2)) / 2.0;
        }
    }
}
