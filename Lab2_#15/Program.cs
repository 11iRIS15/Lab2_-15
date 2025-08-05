using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        int listSize = 10;

        Console.WriteLine($"Enter at least {listSize} integers:");

        for (int i = 0; i < listSize; i++)
        {
            Console.Write($"Number {i + 1}: ");
            numbers.Add(int.Parse(Console.ReadLine()));
        }

        Console.Write("Enter sliding window size (k): ");
        int k = int.Parse(Console.ReadLine());

        if (k > numbers.Count || k <= 0)
        {
            Console.WriteLine("Invalid window size. It must be between 1 and the size of the list.");
            return;
        }

        Console.WriteLine($"\nSliding window sums (window size = {k}):");

        for (int i = 0; i <= numbers.Count - k; i++)
        {
            int windowSum = 0;
            for (int j = i; j < i + k; j++)
            {
                windowSum += numbers[j];
            }
            Console.WriteLine($"Window starting at index {i}: Sum = {windowSum}");
        }
    }
}
