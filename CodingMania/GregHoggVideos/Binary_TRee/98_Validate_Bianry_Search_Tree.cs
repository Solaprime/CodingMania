using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Binary_TRee
{
    /*
     98. Validate Binary Search Tree
Medium
Topics
premium lock icon
Companies
Given the root of a binary tree, determine if it is a valid binary search tree (BST).

A valid BST is defined as follows:

The left subtree of a node contains only nodes with keys strictly less than the node's key.
The right subtree of a node contains only nodes with keys strictly greater than the node's key.
Both the left and right subtrees must also be binary search trees.
 

Example 1:


Input: root = [2,1,3]
Output: true
Example 2:


Input: root = [5,1,4,null,null,3,6]
Output: false
Explanation: The root node's value is 5 but its right child's value is 4.
 

Constraints:

The number of nodes in the tree is in the range [1, 104].
-231 <= Node.val <= 231 - 1
     */

    /*
     
    2
   / \
  1   3
    1 < 2 < 3

    Example 2  [5,1,4,null,null,3,6]

      5
     / \
    1   4      ← 4 is in 5's RIGHT subtree, but 4 < 5 ✗
       / \
      3   6

    this is false, 4 is in right of 5, but 4 is less than 4
     */
    public class _98_Validate_Bianry_Search_Tree
    {
        public bool IsValidBST(TreeNode root)
        {
            return ValidateBST(root, long.MinValue, long.MaxValue);
        }

        public bool ValidateBST(TreeNode node, long min, long max)
        {
            if(node == null)
            {
                return true;   //Empty tree is valid
            }
            if(node.val <= min || node.val >= max)
            {
                return  false;   //outside the allowed range
            }

            //left:new upper limt, right: new lower limit
            return ValidateBST(node.Left, min, node.val) && ValidateBST(node.Right, max, node.val);
        }
    }
}
