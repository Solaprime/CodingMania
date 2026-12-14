using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingMania.GregHoggVideos.RecursiveBacktracking
{
    /*
     17. Letter Combinations of a Phone Number
Medium
Topics
premium lock icon
Companies
Given a string containing digits from 2-9 inclusive, return all possible letter combinations that the number could represent. Return the answer in any order.

A mapping of digits to letters (just like on the telephone buttons) is given below. Note that 1 does not map to any letters.


 

Example 1:

Input: digits = "23"
Output: ["ad","ae","af","bd","be","bf","cd","ce","cf"]
Example 2:

Input: digits = "2"
Output: ["a","b","c"]
 

Constraints:

1 <= digits.length <= 4
digits[i] is a digit in the range ['2', '9'].
     */
    public class _17_LetterCombinations_Of_a_PhoneNumber
    {
        //Note  the Question uSes Image to define the Keypad data so i was Unable to copu
        //Effectively

        private static readonly string[] keypad ={ "", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz" };

        private List<string> result = new List<string>();
        private StringBuilder current = new StringBuilder();


        public IList<string> LetterCombinations(string digits)
        {
            if (digits.Length == 0) return result;   // no digits → no words
            Backtrack(digits, 0);
            return result;
        }


        private void Backtrack(string digits, int index)
        {
            if (index == digits.Length)              // one letter chosen for every digit
            {
                result.Add(current.ToString());      // save the finished word
                return;
            }

            string letters = keypad[digits[index] - '0'];   // letters for THIS digit

            foreach (char letter in letters)
            {
                current.Append(letter);              // choose
                Backtrack(digits, index + 1);        // explore: move to the next digit
                current.Length--;                    // unchoose: remove the last letter
            }
        }

    }
}
