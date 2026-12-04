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

    Note they Used Strictly smaller - Strictly smaller means No duplicates, Equal value make the tree Invliad, 
     */
    public class _98_Validate_Bianry_Search_Tree
    {
        /*
         So the Key Insight: Pass the allowed Range Down, So each node
        has an allowed range (min,max)
        -The ROOT can be anything(-infinity, +infinity)
        -When you go left from a node, Everuthing there must be smaller than that nodes,So the Upper limit becomes the node value.
        the lower Limit stays the same
        -When you go right, Everything must be larger than that node, so the lower limit becomes the node value.The Upper Limit stays the same

        (min, max)

              5  (−∞, +∞)
             / \
  (−∞, 5)   4   6   (5, +∞)
               / \
       (5, 6) 3   7 (6, +∞)
         */
        public bool IsValidBST(TreeNode root)
        {
            //long has more Limit compared to int
            return ValidateBST(root, long.MinValue, long.MaxValue);
        }

        public bool ValidateBST(TreeNode node, long min, long max)
        {
            if(node == null)
            {
                return true;   //Empty tree is valid
            }
            //the normal flow is 
            // min < nide.val < max- For true cases
            //for false = node.val <= min or , node.val >= max
            if(node.val <= min || node.val >= max)
            {
                return  false;   //outside the allowed range
            }

            //left:new upper limt, right: new lower limit
            return ValidateBST(node.Left, min, node.val) && ValidateBST(node.Right, node.val, max);
        }


        /*
         // ✗ WRONG
    public bool IsValidBST(TreeNode root)
    {
        if (root == null) return true;
        if (root.left != null && root.left.val >= root.val) return false;
        if (root.right != null && root.right.val <= root.val) return false;
        return IsValidBST(root.left) && IsValidBST(root.right);
    }

          5
         / \
        4   6
           / \
          3   7

        it will not work for this Solution cause  3 is less than 6 which is valid but 5 (the ancestor of 6 ) is greater than 3

        BST rules is about a node and all of its ancestors. 

         */
    }






    //Using Inordr TraverSal approach
    /*
     the binary tree intorduction mentioned that inorder traversal ofa BST Visit valued i sorted ordr. the reverse is also true.
    a tree is a valid BST exactly when itS Inorder traversal is strictly increasing 
     */

    /*
     Revist this Solution
     
     */

    public class  Inorder_Traversal_Solution()
    {
        private TreeNode prev;

        public bool IsValidBst(TreeNode root)
        {
            prev = null;
            return InOrder(root);
        }

        private bool InOrder(TreeNode node)
        {
            if(node == null)
            {
                return true;
            }
            if (!InOrder(node.Left))
            {
                return false;
            }

            if (prev != null && node.val <= prev.val)
            {
                return false;
            }
            prev = node;

            return InOrder(node.Right);
        }
    }
}
