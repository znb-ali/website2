using System;

class Program
{
    public static void Main()
    {
        Console.WriteLine("Enter a binary number:");
        string binary = Console.ReadLine()!;

        int decimalNumber = 0;

        for (int i = 0; i < binary.Length; i++)
        {
            int digit = binary[i] - '0';

            decimalNumber = decimalNumber * 2 + digit;
        }

        Console.WriteLine("Decimal number: " + decimalNumber);
    }
}