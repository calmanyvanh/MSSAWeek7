/*
Assingment7.1.1

You are a student who has recently taken an exam with your classmates. 
However, the professor has not yet provided the students with a sorted list of exam scores. 
To make things easier, you write a program to sort exam scores in ascending order using the selection sort algorithm. 
This way, you can obtain the sorted list of scores and see how you performed compared to your classmates. 
Also, you choose selection sort since that is an easy way of implementation.

*/

using System;

class Program
{
    static void Main(string[] args)
    {
        // Prompt the user to enter the number of exam scores
        Console.Write("Enter the number of exam scores: ");
        int n = int.Parse(Console.ReadLine());

        // Create an array to hold the exam scores
        int[] scores = new int[n];

        // Prompt the user to enter the exam scores
        Console.WriteLine("Enter the exam scores:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Score {i + 1}: ");
            scores[i] = int.Parse(Console.ReadLine());
        }

        // Sort the exam scores using selection sort
        SelectionSort(scores);

        // Display the sorted exam scores
        Console.WriteLine("Sorted exam scores in ascending order:");
        foreach (int score in scores)
        {
            Console.WriteLine(score);
        }
    }
    static void SelectionSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            // Assume the minimum is the first element
            int minIndex = i;
            // Find the index of the minimum element in the remaining unsorted array
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[minIndex])
                {
                    minIndex = j;
                }
            }

            // Swap the found minimum element with the first element of the unsorted array
            if (minIndex != i)
            {
                int temp = arr[minIndex];
                arr[minIndex] = arr[i];
                arr[i] = temp;
            }
        }
    }
}