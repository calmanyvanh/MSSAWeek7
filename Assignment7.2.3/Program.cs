/*
Assignment7.2.3
Given two strings s and t, return true if t is an anagram of s, and false otherwise.

An Anagram is a word or phrase formed by rearranging the letters of a different word or phrase, typically using all the original letters exactly once.

Example 1:

Input: s = "anagram", t = "nagaram"

Output: true

Example 2:

Input: s = "rat", t = "car"

Output: false
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(IsAnagram("ANAgram", "nagARAm")); // true
        Console.WriteLine(IsAnagram("rat", "car")); // false
    }

    static bool IsAnagram(string s, string t)
    {
        s = s.ToLower();
        t = t.ToLower();
        if (s.Length != t.Length)
        {
            return false;
        }

        int[] count = new int[26];
        for (int i = 0; i < s.Length; i++)
        {
            count[s[i] - 'a']++;
            Console.WriteLine($"Count character {s[i]}: {count[s[i] - 'a']} \n{string.Join(", ", count)}");
            count[t[i] - 'a']--;
            Console.WriteLine($"Count character {t[i]}: {count[t[i] - 'a']} \n{string.Join(", ", count)}");
        }

        foreach (int c in count)
        {
            if (c != 0)
            {
                return false;
            }
        }

        return true;
    }
}

