namespace Rovy.Assignment5_1;

internal class Program
{
    static void Main()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine(" Rovy Assignment 5.1");
        Console.WriteLine(" Palindrome | Sum of Digits | Contains Duplicate");
        Console.WriteLine("==================================================");
        Console.WriteLine();

        int palindromeNumber = 121;
        bool palindromeResult = Solutions.IsPalindrome(palindromeNumber);

        Console.WriteLine("Problem 1: Palindrome Number");
        Console.WriteLine($"Input:  {palindromeNumber}");
        Console.WriteLine($"Output: {palindromeResult}");
        Console.WriteLine();

        Console.WriteLine("Problem 2: Sum of Individual Digits");
        Console.Write("Enter a number: ");

        if (int.TryParse(Console.ReadLine(), out int userNumber))
        {
            int digitSum = Solutions.SumDigits(userNumber);
            Console.WriteLine($"The sum of the digits of the number {userNumber} is: {digitSum}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid integer.");
        }

        Console.WriteLine();
        Console.WriteLine("Problem 3: Contains Duplicate");

        int[][] testArrays =
        {
            new[] { 1, 2, 3, 1 },
            new[] { 1, 2, 3, 4 },
            new[] { 1, 1, 1, 3, 3, 4, 3, 2, 4, 2 }
        };

        foreach (int[] numbers in testArrays)
        {
            bool containsDuplicate = Solutions.ContainsDuplicate(numbers);
            Console.WriteLine($"Input:  [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Output: {containsDuplicate}");
            Console.WriteLine();
        }

        Console.WriteLine("================ End Assignment 5.1 ================");
    }
}
