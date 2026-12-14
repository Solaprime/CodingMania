using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    public class Basic_ExplanationFlow_Recursive_BackTracking
    {
        /*
         Backtraking puts your tree recursion to a new use, In the tree Problmes, the tree was given to you.
        In backtracking, The tree is made of Choices and your recursion explores it

        What  backtracking is - This is way to to try every possible Combination of choices, once choice at a time
        1.) Make a choice
        2.)Explore everythinh that can follow from that choice(by recursing)
        3.) Undo the Choice and try the next option on

        --Step 3 is the backtrack: You step back to where you were, as if the Choice has never happend, So you can
        try a different one 

        An analogy: a maze

You walk through a maze. At every fork you pick a path. If it leads to a dead end, you walk back to the last fork and take a path you haven't tried. If you keep doing this, you'll eventually have tried every route.

Walking back to the fork is the undo step. Without it, you'd be stuck at the dead end.

What kind of problem it solves

Backtracking answers questions like:

"Return all subsets of this array."
"Return all orderings (permutations) of these numbers."
"Find every combination that adds up to a target."
"Can this word be found by walking through a grid of letters?"

The signal is "all", "every", or "generate", usually together with a small input size. You'll see why the input has to be small in section 9.
 

        Every BackTracking problem  is a tree of Decisions, Even though nobody gives you a TreeNode
        Examples: all subsets of [1,2,3] For each Number
        , you make on yes/No decision: put it into the s
        subset or leave it out



                             []
               take 1 /           \ skip 1
                    [1]              []
           take 2 /     \ skip    take 2 /    \ skip
              [1,2]      [1]         [2]       []
             /    \     /   \       /   \     /   \
        [1,2,3] [1,2] [1,3] [1]  [2,3]  [2]  [3]   []

        Each level is a decision about one number.
Each leaf (bottom row) is one finished subset.
There are 8 leaves, and [1, 2, 3] has exactly 8 subsets.

     

        Backtracking is a DFS through this tree. It goes down one branch to a leaf, 
        records the result, comes back up, and tries the other branch. That's the same depth-first walk as Preorder and MaxDepth, 
        except the tree only exists as the sequence of recursive calls.


        3- Template---

        void BackTrack(Where you are in the Problem)
        {
           if(the Curent Path is a complete answer)
           {
           result.Add(new List<int>(current)); //Save a Copy
          return;
           }

         foreach(each choic available from here)
        {
           current.Add(choice);  //Choic3
        Backtrack()   Explore
         current.RemoeAt(current.Count-1)  // 3 Unchose (backtrack)
        }
        }
         


        8. The three families

Most beginner backtracking problems are one of these three. The differences are small but important:

Family	   Example	 Does order matter?  	Loop starts at  	Recurse with	  Save when
Subsets     	78    	  no	                  start	             i + 1       	every call
Combinations 	77	      no	              start              	i + 1        	current.Count == k
Permutations	46	     yes             	     0,        skip used	(no index)	  current.Count == n
         */
    }
}
