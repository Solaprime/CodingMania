using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Binary_TRee
{
    /*
     
    [102. Binary Tree Level Order Traversal](https://leetcode.com/problems/binary-tree-level-order-traversal/)
Medium
Topics
Companies
Hint
Given the `root` of a binary tree, return the level order traversal of its nodes' values. (i.e., from left to right, level by level).
 
Example 1:

```
Input: root = [3,9,20,null,null,15,7]
Output: [[3],[9,20],[15,7]]

```

Example 2:

```
Input: root = [1]
Output: [[1]]

```

Example 3:

```
Input: root = []
Output: []

```

 
Constraints:

* The number of nodes in the tree is in the range `[0, 2000]`.
* `-1000 <= Node.val <= 1000`
     */

    /*
      3          ← level 0
     / \
    9   20       ← level 1
       /  \
      15   7     ← level 2

    Get the item level by level and also move from left to right so the output is
    output  [[3], [9, 20], [15, 7]]
    

    Example 2 a single node gives one level

    Example 3- and empty tree has no level

    We need to use Breadth_First_Search
    So we use a Queue - a queue is FIFO

    Why quue - When you take a node off the Front,you add its Children to the back
    Children alwasy join nehind
     
     */
    public class _102_Binary_Tree_Order_Traversal
    {

        public IList<IList<int>> LevelOrdr(TreeNode root)
        {
            //this will be the array that will hold the result
            var result = new List<IList<int>>();

            if (root == null)
            {
                return result;
            }

            Queue<TreeNode> queue = new Queue<TreeNode>();
            //Start with the rrot
            queue.Enqueue(root);
            //one loop  = one level
            while (queue.Count > 0)
            { 
                //how many nodes are on theis Level
                int levelSize = queue.Count;
                var level = new List<int>();


                for (int i = 0; i < levelSize; i++)
                {
                    TreeNode node = queue.Dequeue();
                    level.Add(node.val);
                    if (node.Left != null)
                    {
                        queue.Enqueue(node.Left);
                    }

                    if (node.Right != null)
                    {
                        queue.Enqueue(node.Right);
                    }
                }

                result.Add(level);
            }
            return result;

        }



        /// <summary>
        /// Using DFS, this Solution is quite Confusing
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public IList<IList<int>> LevelOrderUsingDFS(TreeNode root)
        {
            var result = new List<IList<int>>();
            DFS(root, 0, result);
            return result;
        }

        private void DFS(TreeNode node, int depth, List<IList<int>> result)
        {
            if (node == null) return;

            if (result.Count == depth)          // first time reaching this depth
                result.Add(new List<int>());    // create its list

            result[depth].Add(node.val);        // put the value in its level's list

            DFS(node.Left, depth + 1, result);  // left first keeps each level left-to-right
            DFS(node.Right, depth + 1, result);
        }
    }
}
