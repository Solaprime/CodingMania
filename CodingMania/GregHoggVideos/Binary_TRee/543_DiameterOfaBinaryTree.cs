using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Binary_TRee
{
    /*
     * 
   543. Diameter of Binary Tree
Easy
Topics
premium lock icon
Companies
Given the root of a binary tree, return the length of the diameter of the tree.

The diameter of a binary tree is the length of the longest path between any two nodes in a tree. This path may or may not pass through the root.

The length of a path between two nodes is represented by the number of edges between them.

 

Example 1:


Input: root = [1,2,3,4,5]
Output: 3
Explanation: 3 is the length of the path [4,2,1,3] or [5,2,1,3].
Example 2:

Input: root = [1,2]
Output: 1
 

Constraints:

The number of nodes in the tree is in the range [1, 104].
-100 <= Node.val <= 100


    
     
     
     
     */
    /*
       The diamter is the Length  
     
     */
    class _543_DiameterOfaBinaryTree
    {
<<<<<<< HEAD
        //The diamter is the length of the longest path between any two nodes in the tree,
        //Length is counted in edges
        /*
         *[1,2,3,4,5]
        1
       / \
      2   3
     / \
    4   5
        the longest path 4-2-1-3 or 5-2-1-3 it has 4 nodes and 3 edges, so the answer is 2

        [1,2]

    1
   /
  2

        the ony path is 2-1 which has 1 edhe the naswer is 1
        two things to understand is that  A path foes Up, then down

         */
        private int diameter = 0; //Best path found anywhere so far

        public int DiameterOfBinaryTree(TreeNode root)
        {
            diameter = 0;
            Height(root);
            return diameter;
        }

        private int Height(TreeNode node)
=======

        //Solution without Using a field
        public int DiameterOfBinaryTree(TreeNode root)
        {
            int diameter = 0;
            Height(root,  ref diameter);
            return diameter;
        }

        private int Height(TreeNode node, ref int diameter)
>>>>>>> 2b4a86eadb01ec9cdc41b64d6252ae7f0427ae82
        {
            if (node == null)
            {
                return 0;
            }

<<<<<<< HEAD
            int leftHeight = Height(node.Left);
            int rightHeight = Height(node.Right);

            diameter = Math.Max(diameter, leftHeight + rightHeight);
            return 1 + Math.Max(leftHeight, rightHeight);
=======
            int left = Height(node.Left, ref diameter);
            int right = Height(node.Left, ref diameter);

            diameter = Math.Max(diameter, left + right);
            return 1 + Math.Max(left, right);
>>>>>>> 2b4a86eadb01ec9cdc41b64d6252ae7f0427ae82
        }
    }

    public class  WithField_543_DiameterofBinaryTree
    {

        private int diameter = 0;
        
        public int DiameterOFBianryTree(TreeNode root)
        {
            diameter = 0;
            Height(root);
            return diameter;
        }

        private int Height(TreeNode node)
        {
            if (node == null)
            {
                return 0;
            }
            int lefHeight = Height(node.Left);
            int rightHeight = Height(node.Right);

            //the longest path that turns at this Node
            diameter = Math.Max(diameter, lefHeight + rightHeight);

            //tell the parent how tall i am

            return 1 +Math.Max(lefHeight, rightHeight);
        }
    }
      

}
