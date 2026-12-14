using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Graph
{
    
    public class Basic_Explanation_Of_Graph
    {
        /*
          A tres is a specail king of graph

        A grapgh is a set of Nodes(also called vertices) connected by edges
  0 ─── 1
  │     │
  2 ─── 3 ─── 4
        that is 5 nodes and Edges. Grapghs Model anything that has things
        and connections between them

        Nodes     Edges
        cities    roads
        people    friendship
        Web pages  links
        courses     "must take A before B"
        celss in a grip      "is next to"


        Difference betwwen graph and tree
         a tree is a grapgh with strict rules: one root, ever node has one parent
        and there are no loop, a graph has none of those rules

      ----  Starting Poeint -- the starting point of  tree is the root, Grapgh has no starting point, you can start anywhere
      ----  Conections Per Node --  tree is connected to at most 2 Children, Grapgh can be connected to any number of children point
        --Loops(Cylces) - Tree has not lopp/cycles, A graph can have a loop or Cycle
        --All Connected  - Tree is always Connected, Not necessarily there can be seperate pieces

        in a tree working downward always enda in a leaf , but in  a tree you can keep walking in cycless, except if you remeberw
        where you have been

        Terminology in Grapgh

        Neighbours - nodes directly connected to a nod
        Degree - how many neighbours a node has
        Path - a route along edges
        Cycle - a path that returns to its start
        connected Component - a groupf of node that can all reach each other



         */
    }
}
