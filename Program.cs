
using System;

namespace ConsoleAppRecursionAlgorithms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------- Problem 1 ----------
            Console.WriteLine("Enter a string to find length of last word:");
            string s = Console.ReadLine();
            Console.WriteLine("Length of last word: " + LengthOfLastWord(s));
            Console.WriteLine();

            // ---------- Problem 2 ----------
            Console.Write("How many numbers to print: ");
            int n1 = int.Parse(Console.ReadLine());
            PrintNaturalNumbers(1, n1);
            Console.WriteLine("\n");

            // ---------- Problem 3 ----------
            Console.Write("How many numbers to print: ");
            int n2 = int.Parse(Console.ReadLine());
            PrintReverse(n2);
            Console.WriteLine("\n");

            // ---------- Problem 4 ----------
            Console.Write("Input a string: ");
            string text = Console.ReadLine();

            if (IsPalindrome(text, 0, text.Length - 1))
                Console.WriteLine("The string is Palindrome.");
            else
                Console.WriteLine("The string is NOT Palindrome.");
        }

        // -------------------------------
        // PROBLEM 1
        static int LengthOfLastWord(string s)
        {
            int length = 0;
            int i = s.Length - 1;

            // Skip trailing spaces
            while (i >= 0 && s[i] == ' ')
                i--;

            // Count characters of last word
            while (i >= 0 && s[i] != ' ')
            {
                length++;
                i--;
            }

            return length;
        }

        // -------------------------------
        // PROBLEM 2
        static void PrintNaturalNumbers(int current, int n)
        {
            if (current > n)
                return;

            Console.Write(current + " ");
            PrintNaturalNumbers(current + 1, n);
        }

        // -------------------------------
        // PROBLEM 3
        static void PrintReverse(int n)
        {
            if (n == 0)
                return;

            Console.Write(n + " ");
            PrintReverse(n - 1);
        }

        // -------------------------------
        // PROBLEM 4
        static bool IsPalindrome(string s, int left, int right)
        {
            if (left >= right)
                return true;

            if (s[left] != s[right])
                return false;

            return IsPalindrome(s, left + 1, right - 1);
        }
    }
}
