using System;

class Program
{
    public static void Main()
    {
        Console.WriteLine("Enter first no: ");
        int a = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter second no: ");
        int b = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter third no: ");
        int c = Convert.ToInt32(Console.ReadLine());

        if (a >= b)
        {
            if (a >= c)
            {
                Console.WriteLine("The biggest no is " + a);
            }
            else
            {
                Console.WriteLine("The biggest no is " + c);
            }
        }
        else
        {
            if (b >= c)
            {
                Console.WriteLine("The biggest no is " + b);
            }
            else
            {
                Console.WriteLine("The biggest no is " + c);
            }
        }
 
    }
}