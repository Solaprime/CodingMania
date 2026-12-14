using CodingMania.LeetCodeQuestions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.NewFolder1
{
    /*
     [23. Merge k Sorted Lists](https://leetcode.com/problems/merge-k-sorted-lists/)
Hard
Topics
Companies
You are given an array of `k` linked-lists `lists`, each linked-list is sorted in ascending order.
Merge all the linked-lists into one sorted linked-list and return it.
 
Example 1:

```
Input: lists = [[1,4,5],[1,3,4],[2,6]]
Output: [1,1,2,3,4,4,5,6]
Explanation: The linked-lists are:
[
  1->4->5,
  1->3->4,
  2->6
]
merging them into one sorted linked list:
1->1->2->3->4->4->5->6
```

Example 2:

```
Input: lists = []
Output: []
```

Example 3:

```
Input: lists = [[]]
Output: []
```

 
Constraints:

* `k == lists.length`
* `0 <= k <= 10⁴`
* `0 <= lists[i].length <= 500`
* `-10⁴ <= lists[i][j] <= 10⁴`
* `lists[i]` is sorted in ascending order.
* The sum of `lists[i].length` will not exceed `10⁴`.
     */
    public class _23_Merge_K_Sorted_List
    {
        /*
          you get K-LINKED lIST, EA=ach alrady sorted in ascending order.Join them into one
        sorted linked List and return its head

  List 0:  1 → 4 → 5
List 1:  1 → 3 → 4
List 2:  2 → 6

Merged:  1 → 1 → 2 → 3 → 4 → 4 → 5 → 6
        the Key Inisght is, Only the Fronts mATTER.
        Each list is sorted, so its smallest remaining value is always at iss Front.
        that means the next value in the merged list must be the smallest of the K fronts
        So the algorithm is 
        
 1.)       Look at the front of every list.
2.)Take the smallest front and attach it to the result.
3.)That list's next node becomes its new front.
4.0Repeat until every list is used up.
         */

        /// <summary>
        /// Using Min-Heap of list fronts
        /// </summary>
        /// <param name="lists"></param>
        /// <returns></returns>
        public ListNode MergeKList(ListNode[] lists)
        {
            //Min-Heap; element = the node, priority = its value
            var minHeap = new PriorityQueue<ListNode, int>();

            foreach (ListNode head  in lists)
            {
                //Skip empty List
                if (head != null)
                {
                    minHeap.Enqueue(head, head.val);
                }
            }
            ListNode dummy = new ListNode(0); //PlacehOlder before the real head
            ListNode tail = dummy; //LastNode of the merged List so far

            while (minHeap.Count > 0)
            {
                //Smallest front of all lists
                ListNode smallest = minHeap.Dequeue();
                //attach it
                tail.next = smallest;
                //Move tail Forward
                tail = smallest;

                if (smallest.next != null)
                {
                    minHeap.Enqueue(smallest.next, smallest.next.val);
                }
            }

            return dummy.next;

        }

        /// <summary>
        /// Divinf and Conquest apprach, Built on Leetcod 21 Merge two Sorted List
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public ListNode MergeKLists(ListNode[] lists)
        {
            if (lists.Length == 0) return null;

            int interval = 1;
            while (interval < lists.Length)
            {
                for (int i = 0; i + interval < lists.Length; i += interval * 2)
                    lists[i] = MergeTwo(lists[i], lists[i + interval]);

                interval *= 2;
            }

            return lists[0];
        }
        private ListNode MergeTwo(ListNode a, ListNode b)
        {
            ListNode dummy = new ListNode(0);
            ListNode tail = dummy;

            while (a != null && b != null)
            {
                if (a.val <= b.val) { tail.next = a; a = a.next; }
                else { tail.next = b; b = b.next; }
                tail = tail.next;
            }

            tail.next = (a != null) ? a : b;   // attach whatever is left
            return dummy.next;
        }



    }
}
