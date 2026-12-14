using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.NewFolder1
{
    /*
     1046. Last Stone Weight
Easy
Topics
premium lock icon
Companies
Hint
You are given an array of integers stones where stones[i] is the weight of the ith stone.

We are playing a game with the stones. On each turn, we choose the heaviest two stones and smash them together. Suppose the heaviest two stones have weights x and y with x <= y. The result of this smash is:

If x == y, both stones are destroyed, and
If x != y, the stone of weight x is destroyed, and the stone of weight y has new weight y - x.
At the end of the game, there is at most one stone left.

Return the weight of the last remaining stone. If there are no stones left, return 0.

 

Example 1:

Input: stones = [2,7,4,1,8,1]
Output: 1
Explanation: 
We combine 7 and 8 to get 1 so the array converts to [2,4,1,1,1] then,
we combine 2 and 4 to get 2 so the array converts to [2,1,1,1] then,
we combine 2 and 1 to get 1 so the array converts to [1,1,1] then,
we combine 1 and 1 to get 0 so the array converts to [1] then that's the value of the last stone.
Example 2:

Input: stones = [1]
Output: 1
 

Constraints:

1 <= stones.length <= 30
1 <= stones[i] <= 1000
     
     */
    public class _1046_Last_Stone_Weight
    {
        /*
           Repeatedaly pick the Largest
        -So the Flow is pick the two heaviest Stones Call them y(the heavies) and x (thr second heavoest) so
          x <= y.

        -Smash them together
        let us Imagine Y(the heaviest) and X(the second Heaviest

        first Condition - Y == x (the same weight, both disappear)
        Second Condition  -- y >x , x disappars and Y becomes y-x, then we inser y-x into 
        the Pile

        We repeat this Condition unitl one stone is left, then we return its weight or 0
        if none are left

        why a heap - We need heap cause at every time the two larget Values, and you might add a new value
        y-x back into the Pile

        -Why we should not Use sorted Array, if you should sort the array for the first time, you get the two highest
        then let us say we need to add y-x back into the array. where do we add y-x we might need to resortt
        the array after adding y-x

        So we Use Max-Heap
         
         */

        public int LastStoneWeigh(int[] stones)
        {
            /*
              var heap = new PriorityQueue<int, int>(Comparer<int>.Create ((a, b) => b.CompareTo(a)));
            priorityQueue is a min-heap by default. The Comparer flips the 
            comparison(b compared with a instead of a with b), Which turns it into a max-heap, the 
             */
            //Max heap: the reversed Comparer makes the largest priority
            var heap = new PriorityQueue<int, int>(Comparer<int>.Create ((a, b) => b.CompareTo(a)));

            foreach (int stone  in stones)
            {
                heap.Enqueue(stone, stone);
            }

            //Need at eleast twp stones to Smash
            while (heap.Count > 1)
            {
                int y = heap.Dequeue();  // Heaviest
                int x = heap.Dequeue(); // Second heaviest

                if (y != x)
                {
                    //LeftOvver goes back into the Pile
                    heap.Enqueue(y - x, y - x); 
                    //IF Y==X BOTH ARE DESTROYED, SO  OTHINH GOES BACK
                }
                //
            }

            return heap.Count == 0 ? 0 : heap.Peek();
        }
    }

}
