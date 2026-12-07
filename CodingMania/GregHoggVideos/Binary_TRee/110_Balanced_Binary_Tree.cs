using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Binary_TRee
{
    /*
     110. Balanced Binary Tree
Easy
Topics
premium lock icon
Companies
Given a binary tree, determine if it is height-balanced.

 

Example 1:


Input: root = [3,9,20,null,null,15,7]
Output: true
Example 2:


Input: root = [1,2,2,3,3,null,null,4,4]
Output: false
Example 3:

Input: root = []
Output: true
 

Constraints:

The number of nodes in the tree is in the range [0, 5000].
-104 <= Node.val <= 104
     
     */
    class _110_Balanced_Binary_Tree
    {

        public bool IsBalanced(TreeNode root)
        {
            if (root == null)
            {
                return false;
            }

            int leftDepth = FindMaximumDepth(root.Left);
            int rightDepth = FindMaximumDepth(root.Right);
            if (Math.Abs(leftDepth - rightDepth) > 1)
            {
                return false;
            }
            //  return 

            return IsBalanced(root.Left) && IsBalanced(root.Right); 
        }

       private int FindMaximumDepth(TreeNode node)
        {

            if (node == null)
            {
                return 0;

            }

            int leftDepth = FindMaximumDepth(node.Left);
            int righDepth = FindMaximumDepth(node.Right);


            return 1 + Math.Max(leftDepth, righDepth);
        }

    }
}
