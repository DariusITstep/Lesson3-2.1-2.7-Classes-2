using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Text;

namespace Lesson3_2._1_2._7__Classes_2
{
    internal class Methods // TASK 1-3(support)
    {
        // TASK 1(support)
        public static void printSquare(int side, string symbol)
        {
            if (side < 1 || side > 10) side = 1;
            if (symbol == null || symbol.Length == 0) symbol = "*";
        
            for (int i = 0; i < side; ++i)
            {
                for (int j = 0; j < side; ++j)
                {
                    if (i == 0 || i == side - 1 || j == 0 || j == side - 1)
                    {
                        Console.Write(symbol + " ");
                    }
                    else Console.Write("  ");                    
                }
                Console.WriteLine();
            }
        }

        // TASK 2(support)
        public static bool isPalindrome(string str)
        {
            if (str == null) return false;
            foreach (char c in str)
            {
                if (!char.IsDigit(c)) return false;
            }
            int left = 0, right = str.Length - 1;
            while (left < right)
            {
                if (str[left] != str[right]) return false;
                ++left;
                --right;
            }
            return true;
        }

        // TASK 3(support)
        public static int[] deleteElements(int[] baseArr, int[] elArr)
        {
            if (baseArr == null || elArr == null) return baseArr;
            List<int> result = new List<int>();
            HashSet<int> elSet = new HashSet<int>(elArr);
            foreach (int num in baseArr)
            {
                if (!elSet.Contains(num)) result.Add(num);
            }
            baseArr = result.ToArray();
            return baseArr;
        }
    }
}

