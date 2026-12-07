using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Binary_TRee
{
    /*
     105. Construct Binary Tree from Preorder and Inorder Traversal
Medium
Topics
premium lock icon
Companies
Given two integer arrays preorder and inorder where preorder is the preorder traversal of a binary tree and inorder is the inorder traversal of the same tree, construct and return the binary tree.

 

Example 1:


Input: preorder = [3,9,20,15,7], inorder = [9,3,15,20,7]
Output: [3,9,20,null,null,15,7]
Example 2:

Input: preorder = [-1], inorder = [-1]
Output: [-1]
 

Constraints:

1 <= preorder.length <= 3000
inorder.length == preorder.length
-3000 <= preorder[i], inorder[i] <= 3000
preorder and inorder consist of unique values.
Each value of inorder also appears in preorder.
preorder is guaranteed to be the preorder traversal of the tree.
inorder is guaranteed to be the inorder traversal of the tree.
     
     */

    /*
     Most questions you have worked with you are given a tree and produced traversals output. Here you are given the output and must rebuild the tree
    you get two arrays from the same tree
    preOrder: the values in preorder(node, left, right)
    inOrder: the values in preorder(left, node, right)

    Example 1
  preorder = [3, 9, 20, 15, 7]
inorder  = [9, 3, 15, 20, 7]

      3
     / \
    9   20
       /  \
      15   7

    Why you need both  arrays
    e,g

  1          1
 /            \
2              2
    preorder- [1,2] Same Preorder for both left and right
    inoreder- [2,1] for the left and [1,2] for the Right


    Key Fact - Prorder vists the bde first, So preOrder[0] is alwasys the root
    2nd fact- Inorder tells you what is left and right of the root, 
    Inorder visits the Left subtree, then the node, then the right subtree.So once you find the root in inorder, everything beofre it is the left subtree and everything after is the right subtree
     */
    class _105_Construct_Binary_Tree_From_PreOrder_and_InOrder_Traversal
    {

        public TreeNode BuildTree(int[] preOrder, int[] inOrder)
        {
            if(preOrder.Length == 0)
            {
                return null;
            }

            var root = new TreeNode(preOrder[0]);
            //mID == IS THE NUMBER OF NODES IN THE LEFT SUBTREE, 
            //sO YOU ARE GOING TO FIND where preOrder[0] occurs at Inorder...The Occurence/Index is the Mid point
            int mid = Array.IndexOf(inOrder, preOrder[0]);

            root.Left = BuildTree(preOrder[1..(mid + 1)], inOrder[..mid]);
            root.Right = BuildTree(preOrder[(mid + 1)..], inOrder[(mid + 1)..]);

            return root;


        }
        /*
The slicing syntax

array[a..b] is C#'s range syntax. It creates a new array from index a up to but not including b. Leaving out a number means "from the start" or "to the end":
         
         */
    }


    public class Solution2
    {
        private int preIndex;                          // next value to use from preorder
        private Dictionary<int, int> inorderIndex;     // value → position in inorder

        public TreeNode BuildTree(int[] preorder, int[] inorder)
        {
            preIndex = 0;
            inorderIndex = new Dictionary<int, int>();
            for (int i = 0; i < inorder.Length; i++)
                inorderIndex[inorder[i]] = i;

            return Build(preorder, 0, inorder.Length - 1);
        }

        // Build the subtree whose values are inorder[inLeft..inRight] (inclusive)
        private TreeNode Build(int[] preorder, int inLeft, int inRight)
        {
            if (inLeft > inRight) return null;          // empty range → no subtree

            int rootVal = preorder[preIndex];           // next preorder value is this subtree's root
            preIndex++;
            TreeNode root = new TreeNode(rootVal);

            int mid = inorderIndex[rootVal];            // where the root sits in inorder

            root.Left = Build(preorder, inLeft, mid - 1);    // everything left of mid
            root.Right = Build(preorder, mid + 1, inRight);   // everything right of mid

            return root;
        }
    }
}
