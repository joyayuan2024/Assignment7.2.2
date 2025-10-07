//Given a string s, reverse only all the vowels in the string and return it.
//The vowels are 'a', 'e', 'i', 'o', and 'u', and they can appear in both lower
//and upper cases, more than once.

//Example 1:

//Input: s = "hello"

//Output: "holle"

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string input = Console.ReadLine();

        string result = ReverseVowels(input);
        Console.WriteLine($"Output: {result}");
    }

    static string ReverseVowels(string s)
    {
        // Define vowel set for quick lookup
        HashSet<char> vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };

        char[] chars = s.ToCharArray();
        int left = 0, right = s.Length - 1;

        // Two-pointer approach
        while (left < right)
        {
            // Move left pointer until a vowel is found
            while (left < right && !vowels.Contains(chars[left]))
                left++;

            // Move right pointer until a vowel is found
            while (left < right && !vowels.Contains(chars[right]))
                right--;

            // Swap the vowels
            if (left < right)
            {
                char temp = chars[left];
                chars[left] = chars[right];
                chars[right] = temp;
                left++;
                right--;
            }
        }

        return new string(chars);
    }
}
