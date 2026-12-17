using System;
class Program
{
    static void Main()
    {
        int binary, decimalNumber = 0;
        int remainder;
        int power = 1;
        Console.WriteLine("Enter a binary number:");
        binary = Convert.ToInt32(Console.ReadLine());
        while (binary > 0)
        {
            remainder = binary % 10;
            decimalNumber = decimalNumber + (remainder * power);
            power = power * 2;
            binary = binary / 10;
        }
        Console.WriteLine("Decimal Number = " + decimalNumber);
    }
}