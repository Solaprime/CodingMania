using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.NewFolder1
{
    /*
     973. K Closest Points to Origin
Medium
Topics
premium lock icon
Companies
Given an array of points where points[i] = [xi, yi] represents a point on the X-Y plane and an integer k, return the k closest points to the origin (0, 0).

The distance between two points on the X-Y plane is the Euclidean distance (i.e., √(x1 - x2)2 + (y1 - y2)2).

You may return the answer in any order. The answer is guaranteed to be unique (except for the order that it is in).

 

Example 1:


Input: points = [[1,3],[-2,2]], k = 1
Output: [[-2,2]]
Explanation:
The distance between (1, 3) and the origin is sqrt(10).
The distance between (-2, 2) and the origin is sqrt(8).
Since sqrt(8) < sqrt(10), (-2, 2) is closer to the origin.
We only want the closest k = 1 points from the origin, so the answer is just [[-2,2]].
Example 2:

Input: points = [[3,3],[5,-1],[-2,4]], k = 2
Output: [[3,3],[-2,4]]
Explanation: The answer [[-2,4],[3,3]] would also be accepted.
 

Constraints:

1 <= k <= points.length <= 104
-104 <= xi, yi <= 104
     
     */
    public class _973_K_Closest_Points_To_Origin
    {
        /*
         
        [[1,3],[-2,2]], k = 1
        1^2 + 3^2 = 10, squareroot(10) = 3.16;

        [-2,2]= -2^2 +2^2 = 8, squareroot(8) = 2.83

      Point	x² + y²
(3, 3)	9 + 9 = 18
(5, −1)	25 + 1 = 26
(−2, 4)	4 + 16 = 20

        we cam as well skip the SqaureRoot, a > n then squareroot of this two value will also apply
         */

        public int[][] KthClosest(int[][] points, int k)
        {
            var maxHeap = new PriorityQueue<int[], int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));

            foreach (int[] point in points)
            {
                int dist = point[0] * point[0] + point[1] * point[1];
                maxHeap.Enqueue(point, dist);

                if (maxHeap.Count > k)
                {
                    maxHeap.Dequeue();
                }
            }

            int[][] result = new int[k][];
            for (int i = 0; i < k; i++)
                result[i] = maxHeap.Dequeue();

            return result;
        }
    }
}
