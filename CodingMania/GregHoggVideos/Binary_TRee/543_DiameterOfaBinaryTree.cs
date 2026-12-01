using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Binary_TRee
{
    class _543_DiameterOfaBinaryTree
    {

        //Solution without Using a field
        public int DiameterOfBinaryTree(TreeNode root)
        {
            int diameter = 0;
            Height(root,  ref diameter);
            return diameter;
        }

        private int Height(TreeNode node, ref int diameter)
        {
            if (node == null)
            {
                return 0;
            }

            int left = Height(node.Left, ref diameter);
            int right = Height(node.Left, ref diameter);

            diameter = Math.Max(diameter, left + right);
            return 1 + Math.Max(left, right);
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
