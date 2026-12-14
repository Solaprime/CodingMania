using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     
     51. N-Queens
Hard
Topics
premium lock icon
Companies
The n-queens puzzle is the problem of placing n queens on an n x n chessboard such that no two queens attack each other.

Given an integer n, return all distinct solutions to the n-queens puzzle. You may return the answer in any order.

Each solution contains a distinct board configuration of the n-queens' placement, where 'Q' and '.' both indicate a queen and an empty space, respectively.

 

Example 1:


Input: n = 4
Output: [[".Q..","...Q","Q...","..Q."],["..Q.","Q...","...Q",".Q.."]]
Explanation: There exist two distinct solutions to the 4-queens puzzle as shown above
Example 2:

Input: n = 1
Output: [["Q"]]
 

Constraints:

1 <= n <= 9
     */
    public class _51_NQueens
    {
        private List<IList<string>> result = new List<IList<string>>();
        private char[][] board;
        private bool[] cols, diag, antiDiag;


        public IList<IList<string>> SolveNQueens(int n)
        {
            board = new char[n][];
            for (int r = 0; r < n; r++)
            {
                board[r] = new char[n];
                Array.Fill(board[r], '.');              // start with an empty board
            }

            cols = new bool[n];
            diag = new bool[2 * n - 1];
            antiDiag = new bool[2 * n - 1];

            Backtrack(0, n);
            return result;
        }

        private void Backtrack(int row, int n)
        {
            if (row == n)                               // a queen in every row
            {
                var snapshot = new List<string>();
                foreach (char[] r in board)
                    snapshot.Add(new string(r));        // copy each row as a string
                result.Add(snapshot);
                return;
            }

            for (int col = 0; col < n; col++)
            {
                int d = row - col + n - 1;
                int a = row + col;

                if (cols[col] || diag[d] || antiDiag[a])
                    continue;                           // this square is attacked

                board[row][col] = 'Q';                  // choose: place the queen
                cols[col] = diag[d] = antiDiag[a] = true;

                Backtrack(row + 1, n);                  // explore: next row

                board[row][col] = '.';                  // unchoose: remove the queen
                cols[col] = diag[d] = antiDiag[a] = false;
            }
        }

    }
}
