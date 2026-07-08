using System.Collections.Generic;

namespace Rovy.Assignment5_1;

public static class Solutions
{
    public static bool IsPalindrome(int x)
    {
        if (x < 0 || (x % 10 == 0 && x != 0))
        {
            return false;
        }

        int reversedHalf = 0;

        while (x > reversedHalf)
        {
            int lastDigit = x % 10;
            reversedHalf = reversedHalf * 10 + lastDigit;
            x /= 10;
        }

        return x == reversedHalf || x == reversedHalf / 10;
    }

    public static int SumDigits(int number)
    {
        int sum = 0;
        long remainingNumber = Math.Abs((long)number);

        while (remainingNumber > 0)
        {
            int lastDigit = (int)(remainingNumber % 10);
            sum += lastDigit;
            remainingNumber /= 10;
        }

        return sum;
    }

    public static bool ContainsDuplicate(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);

        HashSet<int> seenNumbers = new();

        foreach (int number in nums)
        {
            if (!seenNumbers.Add(number))
            {
                return true;
            }
        }

        return false;
    }
}
