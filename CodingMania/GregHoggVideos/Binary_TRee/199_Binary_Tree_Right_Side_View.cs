using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Binary_TRee
{
    /*
     [199. Binary Tree Right Side View](https://leetcode.com/problems/binary-tree-right-side-view/)
Medium
Topics
Companies
Given the `root` of a binary tree, imagine yourself standing on the right side of it, return the values of the nodes you can see ordered from top to bottom.
 
Example 1:
Input: root = [1,2,3,null,5,null,4]
Output: [1,3,4]
Explanation:

Example 2:
Input: root = [1,2,3,4,null,null,null,5]
Output: [1,3,4,5]
Explanation:

Example 3:
Input: root = [1,null,3]
Output: [1,3]
Example 4:
Input: root = []
Output: []
 
Constraints:

* The number of nodes in the tree is in the range `[0, 100]`.
* `-100 <= Node.val <= 100`
     */

    /*
     Binary Tree Right Side view , If you look at a tree from the right of it , tou will see 
    tree closest to you, EVERTYHING behind it is hidden. So return thr visible values from top to bottom

    Example 1: [1,2,3,null,5,null,4]

        1        ← see 1
       / \
      2   3      ← see 3 (2 is hidden behind it)
       \   \
        5   4    ← see 4 (5 is hidden behind it)
    output:[1,3,4]


    Example 2 
    Example 2: [1,2,3,4,null,null,null,5]

          1      ← see 1
         / \
        2   3    ← see 3
       /
      4          ← see 4
     /
    5            ← see 5

    Output: [1, 3, 4, 5], Node 4 and 5 are on the left Side of the tree, but you still se them. on thier
    levles,nothing sit to thier right to block them So they are the rightmost nodes on those level


    Example 3: [1,null,3]
    1
     \
      3
    Output: [1, 3]
     */
    public class _199_Binary_Tree_Right_Side_View
    {

        /* Compare 102 and 199 together
         
         // 102. Level Order                          // 199. Right Side View
var level = new List<int>();                 // (no per-level list)

for (int i = 0; i < levelSize; i++)          for (int i = 0; i < levelSize; i++)
{                                            {
    var node = queue.Dequeue();                  var node = queue.Dequeue();
    level.Add(node.val);                         if (i == levelSize - 1)        ← changed
                                                     result.Add(node.val);
    // enqueue children                          // enqueue children
}                                            }
result.Add(level);                           // (nothing here)
         
         
         
         */
        public IList<int> RightSideView(TreeNode root)
        {
            var result = new List<int>();
            if (root == null)
            {
                return result;
            }

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                int levelSize = queue.Count;
                for (int i = 0; i < levelSize; i++)
                {
                    TreeNode node = queue.Dequeue();

                    /*
                     i counts from 0 to levelSize - 1 within the level. Because children are enqueued left before right, 
                    each level comes out of the queue in left-to-right order. 
                    So the node at i == levelSize - 1,
                    the last one, is the rightmost, the one you'd see.
                     
                     */
                    if (i == levelSize -1)
                    {
                        result.Add(node.val);
                    }

                    if (node.Left!=null)
                    {
                        queue.Enqueue(node.Left);
                    }
                    if (node.Right != null)
                    {
                        queue.Enqueue(node.Right);
                    }
                }
            }
            return result;
        }


        /*
         Revisit this DFs Solution
         
         */
        public IList<int> RighSideViewWithDfs(TreeNode root)
        {
            var result = new List<int>();
            DFSSolution(root, 0, result);
            return result;
        }
        private void DFSSolution(TreeNode node, int depth, List<int> result)
        {
            if (node == null)
            {
                return;
            }
            if (result.Count == depth)  //First Node seen at this depth
            {
                result.Add(node.val);
            }

            DFSSolution(node.Right, depth + 1, result); // Right first
            DFSSolution(node.Left, depth + 1, result);
        }
  
    }
}
