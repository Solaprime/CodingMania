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

        Undirected and Directed
        Undirected - Edges go both ways, like a two way road 
        Directed - edges have a directiom, Like a one-way stree

        Weighted- Some grapgh have a number on each edge, Such as distance or a cost
        Unweighted -No Number, e.g you want to find shorted distace to a distance you have w result 5km and 10km long Cut road



        How a grapgh is stored
        what leetCode usually gives you: and Edge List
        
        n = 5
edges = [[0,1], [0,2], [1,3], [2,3], [3,4]]


  0 ─── 1
  │     │
  2 ─── 3 ─── 4
       
        n=5 means there are 5 nodes, numbered 0,1,2,3,4

Pair	  Meaning	            in the picture
[0,1]	0 and 1 are connected	the top line
[0,2]	0 and 2 are connected	the left line
[1,3]	1 and 3 are connected	the right vertical line
[2,3]	2 and 3 are connected	the bottom-middle line
[3,4]	3 and 4 are connected	the line out to 4



        apart from edgeList we need an adjacecnyList to handles things
        Imagine a party where someone wrote down every handshake as it happened:

 0 shook hands with 1
0 shook hands with 2
1 shook hands with 3
2 shook hands with 3
3 shook hands with 4

        above is the edge List, it is a complete record, but now try answering, who did 3 shake hands with
        you have to read every line and Pick out the ones that mention 3.


  0 shook hands with 1   ← no 3
0 shook hands with 2   ← no 3
1 shook hands with 3   ← yes: 1
2 shook hands with 3   ← yes: 2
3 shook hands with 4   ← yes: 4

        answer 1, 2 and 4. but we had to read the whole list to find out. that is ia reducnat proces
        so we need to keep a storage for that that is how adjacency List Comes in

 0: [1, 2]        ← 0 shook hands with 1 and 2
1: [0, 3]        ← 1 shook hands with 0 and 3
2: [0, 3]        ← 2 shook hands with 0 and 3
3: [1, 2, 4]     ← 3 shook hands with 1, 2 and 4
4: [3]           ← 4 shook hands with 3

        now if we wan to know ho 3 shake handsw with? we go 3, List and rad it


        -DFS
        -BFS

        11. Recognising a graph problem
The problem says…	           Think
-----a grid with "islands", "regions", "connected cells"=====	grid DFS/BFS, counting components
--"minimum steps", "shortest path", "fewest moves", unweighted	====BFS with levels
---something spreads over time from several places	======multi-source BFS
----"connections", "friends", "network", given as pairs	build an adjacency list,======== then DFS/BFS
"---prerequisites", "dependencies", "order of tasks"	=====directed graph, topological sort
----"copy the graph"	=====DFS/BFS with a dictionary from original to copy (like Copy List with Random Pointer)
         */
    }
}
