using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     79. Word Search
Medium
Topics
premium lock icon
Companies
Given an m x n grid of characters board and a string word, return true if word exists in the grid.

The word can be constructed from letters of sequentially adjacent cells, where adjacent cells are horizontally or vertically neighboring. The same letter cell may not be used more than once.

 

Example 1:


Input: board = [["A","B","C","E"],["S","F","C","S"],["A","D","E","E"]], word = "ABCCED"
Output: true
Example 2:


Input: board = [["A","B","C","E"],["S","F","C","S"],["A","D","E","E"]], word = "SEE"
Output: true
Example 3:


Input: board = [["A","B","C","E"],["S","F","C","S"],["A","D","E","E"]], word = "ABCB"
Output: false
 

Constraints:

m == board.length
n = board[i].length
1 <= m, n <= 6
1 <= word.length <= 15
board and word consists of only lowercase and uppercase English letters.
 

Follow up: Could you use search pruning to make your solution faster with a larger board?
     
     */
    public class _79_Word_Search
    {
        public bool Exist(char[][] board, string word)
        {
            for (int r = 0; r < board.Length; r++)
            {
                for (int c = 0; c < board[0].Length; c++)
                {
                    if (DFs(board, word, r, c, 0))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool DFs(char[][] board, string word, int r, int c, int index)
        {
            if (index == word.Length)
            {
                return true;
            }

            if (r < 0 || c < 0 || r >= board.Length || c >= board[0].Length)
            {
                return false;
            }

            if (board[r][c] != word[index])
            {
                return false;
            }

            char saved = board[r][c];
            board[r][c] = '#';                                        // choose: mark as used

            bool found = DFs(board, word, r + 1, c, index + 1)        // explore: down
                      || DFs(board, word, r - 1, c, index + 1)        //          up
                      || DFs(board, word, r, c + 1, index + 1)        //          right
                      || DFs(board, word, r, c - 1, index + 1);       //          left

            board[r][c] = saved;                                      // unchoose: restore
            return found;
        }
    }
}
