using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Binary_TRee
{
    /*
     230. Kth Smallest Element in a BST
Medium
Topics
premium lock icon
Companies
Hint
Given the root of a binary search tree, and an integer k, return the kth smallest value (1-indexed) of all the values of the nodes in the tree.

 

Example 1:


Input: root = [3,1,4,null,2], k = 1
Output: 1
Example 2:


Input: root = [5,3,6,2,4,null,null,1], k = 3
Output: 3
 

Constraints:

The number of nodes in the tree is n.
1 <= k <= n <= 104
0 <= Node.val <= 104
 

Follow up: If the BST is modified often (i.e., we can do insert and delete operations) and you need to find the kth smallest frequently, how would you optimize?
     */



    /*
     Example 1: [3,1,4,null,2], k = 1
      3
     / \
    1   4
     \
      2
    the values i ord 1,2,3,4.The 1st Smallest is 1


    Example 2
    Example 2: [5,3,6,2,4,null,null,1], k = 3
          5
         / \
        3   6
       / \
      2   4
     /
    1
    The values in order are 1, 2, 3, 4, 5, 6. The 3rd smallest is 3.
     */
    class _230_kth_Smallest_Element_In_A_BST
    {
        //The key Insight Inordr =Sorted, inorder traversl(left, node, right) of a BST visits the values in increasing order. at any node, evertything on thr left is smaller and everythin on the right is larger. InOrder vists all the smaller ones First,  then the node, then all the larger ones. since thats true at every node, the whole traversal comes out sorted, so theKth-Samlles value is simple the k-th Node visited by an inorder traversal.


        //First Solution: Collect everything then Pick, This apparoch Collect everythin then Pick___ So basically do an Inorder traversal, put every value into a list and retur

        

        public int KtheSmallest(TreeNode root, int k)
        {
            var sorted = new List<int>();
            InOrder(root, sorted);
            return sorted[k - 1];
        }

        private void  InOrder(TreeNode node, List<int> sorted)
        {
            if(node == null)
            {
                return;
            }
            InOrder(node.Left, sorted);
            sorted.Add(node.val);
            InOrder(node.Right, sorted);
        }


        //Thirs Solutuon Flow 
        /////
        ///////
        //////
        ///using Iterative WorkFlow

        public int KthSmallest(TreeNode root, int k)
        {
            Stack<TreeNode> stack = new Stack<TreeNode>();
            TreeNode current = root;

            while (current != null || stack.Count > 0)
            {
                // Go as far left as possible, remembering the path
                while (current != null)
                {
                    stack.Push(current);
                    current = current.Left;
                }

                // The top of the stack is the smallest unvisited node
                current = stack.Pop();
                k--;
                if (k == 0) return current.val;

                // Now handle its right subtree
                current = current.Right;
            }

            return -1;   // never reached, because k <= n
        }

    }

    //Keep the Current Count and Reduce till you get to zero Flow
    //Second Solutuion

    public class SecondSolution
    {
        private int count;
        private int result;

        public int KthSmallest(TreeNode root, int k)
        {
            count = k;
            InOrder(root);
            return result;
        }
        private void InOrder(TreeNode node)
        {
            if(node == null || count ==0)
            {
                return;
            }

            InOrder(node.Left);

            if (count == 0)
            {
                return;
            }

            count--;
            if (count ==0)
            {
                result = node.val;
                return;
            }

            InOrder(node.Right);
        }
    }
}
