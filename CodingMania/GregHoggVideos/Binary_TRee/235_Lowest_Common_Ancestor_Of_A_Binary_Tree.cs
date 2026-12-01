using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Binary_TRee
{
    /*
     235. Lowest Common Ancestor of a Binary Search Tree
Medium
Topics
premium lock icon
Companies
Given a binary search tree (BST), find the lowest common ancestor (LCA) node of two given nodes in the BST.

According to the definition of LCA on Wikipedia: “The lowest common ancestor is defined between two nodes p and q as the lowest node in T that has both p and q as descendants (where we allow a node to be a descendant of itself).”

 

Example 1:


Input: root = [6,2,8,0,4,7,9,null,null,3,5], p = 2, q = 8
Output: 6
Explanation: The LCA of nodes 2 and 8 is 6.
Example 2:


Input: root = [6,2,8,0,4,7,9,null,null,3,5], p = 2, q = 4
Output: 2
Explanation: The LCA of nodes 2 and 4 is 2, since a node can be a descendant of itself according to the LCA definition.
Example 3:

Input: root = [2,1], p = 2, q = 1
Output: 2
 

Constraints:

The number of nodes in the tree is in the range [2, 105].
-109 <= Node.val <= 109
All Node.val are unique.
p != q
p and q will exist in the BST.
     
     */


    /*
     the Lowest Common Ancestor of a BST:
    BST - everything in its left subtree is smaller and everything in its right is larger

             6
          /   \
         2     8
        / \   / \
       0   4 7   9
          / \
         3   5
    Check it: everything left of 6 (2, 0, 4, 3, 5) is smaller than 6, 
    and everything right of 6 (8, 7, 9) is larger. Left of 2 is 0 (smaller),
    and right of 2 is 4, 3 and 5 (all larger). The rule holds at every node.
     
    What is an ancestor ??
    an ancestor of a node is any node on the  path from the root  down to it.
    think of a family tree:, your parent, grandParent, great-grandparent and so on

    the ancestors of 3 are 6,2,4 and 3 itself(look at this Definition, note 3 can count as it ancestor 
    of itself) i.e(a node can be descendant of itSelf)

    So what is the Lowest Common Ancestor? for two nodes p and q
    -A common ancestor is an ancestor of both p and q
    -the lowest common ancestor is the Common one furthese down the tree, the Closet to p and q

  -----  Example using the tree above if p =2 and q=8 then the answer is 6
  -----  Example using the tree above if p =2 and q=4 then the answer is 2
    this is the descendat of itself case

the key Insight: To find where P and q Split.
    start at the root and ask where p and Q are compared with the Current node 
    there are only three possibilites



    Case 1- Both  P and q are smaller than the Current node, That means both are in the left Subtree -- so go left
    Case 2- Both  P and q are Larger  than the Current node, That means both are in the right Subtree -- so go right
    anything else- they Split here or one of them is this Node - this node is the answer

    Why the Split point is the answer
    Suppose P is smaller than the current Node and q is large
    p < Smaller CurrentNode < q -- that means --  CurrentNode
                                                      / \
                                                     p   q
    No lower node can be, Any node further down is only the left subtree or only the right Subtree.
    So it can not have both p and q beneath it 


    Because it is BST is very easy, if it is ordinary Binary Tree you would gave to search both Sides
     */
    public class _235_Lowest_Common_Ancestor_Of_A_Binary_Tree
    {

        public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q)
        {
            TreeNode current = root;
            while (current != null)
            {
                if (p.val < current.val && q.val < current.val)
                {
                    //both on the left -> go left 
                    current = current.Left;
                }
                else if (q.val > current.val && p.val > current.val)
                {
                    //Both on the right -Go right
                    current = current.Left;
                }
                else
                {
                    //they Split here or one is here
                    return current;
                }
            }

            return current;
        }


        /// <summary>
        /// Revist this Solution
        /// </summary>
        /// <param name="root"></param>
        /// <param name="p"></param>
        /// <param name="q"></param>
        /// <returns></returns>
        public TreeNode LowestCommonAncestorRecursionSolution(TreeNode root, TreeNode p, TreeNode q)
        {
            if (p.val < root.val && q.val < root.val)
                return LowestCommonAncestor(root.Left, p, q);

            if (p.val > root.val && q.val > root.val)
                return LowestCommonAncestor(root.Right, p, q);

            return root;
        }
    }


}
