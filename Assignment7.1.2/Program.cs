/*
You are given two strings word1 and word2. 
Merge the strings by adding letters in alternating order, starting with word1. 
If a string is longer than the other, append the additional letters onto the end of the merged string.
Return the merged string.

Example 1:
Input: word1 = "abc", word2 = "pqr"
Output: "apbqcr"
Explanation: The merged string will be merged as so:
word1: a b c
word2: p q r
merged: a p b q c r


Example 2:
Input: word1 = "ab", word2 = "pqrs"
Output: "apbqrs"
Explanation: Notice that as word2 is longer, "rs" is appended to the end.
word1: a b
word2: p q r s
merged: a p b q r s

*/


using System;
using System.Text;  

class Program
{
    static void Main(string[] args)
    {
        string word1 = "abc";
        string word2 = "pqrewrwer";
        string mergedString = MergeStrings(word1, word2);
        Console.WriteLine(mergedString); // Output: "apbqcr"
    }
    static string MergeStrings(string word1, string word2)
    {
        StringBuilder merged = new StringBuilder();
        int length1 = word1.Length;
        int length2 = word2.Length;
        int maxLength = Math.Max(length1, length2);
        for (int i = 0; i < maxLength; i++)
        {
            if (i < length1)
            {
                merged.Append(word1[i]);
                Console.WriteLine($"word1[{i}]: {word1[i]}");

            }
            if (i < length2)
            {
                merged.Append(word2[i]);
                Console.WriteLine($"word2[{i}]: {word2[i]}");

            }
        }
        return merged.ToString();
    }
}
