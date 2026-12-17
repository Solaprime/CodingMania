using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.Graph
{
    /*
     200. Number of Islands
Medium
Topics
premium lock icon
Companies
Given an m x n 2D binary grid grid which represents a map of '1's (land) and '0's (water), return the number of islands.

An island is surrounded by water and is formed by connecting adjacent lands horizontally or vertically. You may assume all four edges of the grid are all surrounded by water.

 

Example 1:

Input: grid = [
  ["1","1","1","1","0"],
  ["1","1","0","1","0"],
  ["1","1","0","0","0"],
  ["0","0","0","0","0"]
]
Output: 1
Example 2:

Input: grid = [
  ["1","1","0","0","0"],
  ["1","1","0","0","0"],
  ["0","0","1","0","0"],
  ["0","0","0","1","1"]
]
Output: 3
 

Constraints:

m == grid.length
n == grid[i].length
1 <= m, n <= 300
grid[i][j] is '0' or '1'.
     
     */
    public class _200_Number_Of_Islands
    {
        public int NumIslands(char[][] grid)
        {
            //From the Question if you cluster Land together,
            //It becomes one Island
            int islands =0;
            for (int r = 0; r < grid.Length; r++)
            {
                for (int c = 0; c < grid[r].Length; c++)
                {
                    if (grid[r][c] == '1')
                    {
                        //Found a new island
                        islands++;
                        //MArk the whole island as visited
                        Sink(grid, r, c);
                    }
                }
            }
            return islands;
        }

        private void Sink(char[][] grid, int r, int c)
        {
            if (r < 0 || c < 0 || r >= grid.Length || c <= grid[0].Length)
            {
                //This shows it is off the grid
                return;
            }

            //Sea or already sunk! ignore
            if (grid[r][c] != '1')
            {
                return;
            }
            //Mark visted by turning Land into water
            grid[r][c] = '0';

            Sink(grid, r + 1, c);
            Sink(grid, r -1, c);
            Sink(grid, r, c+1);
            Sink(grid, r, c-1);
            
        }
    }
}
