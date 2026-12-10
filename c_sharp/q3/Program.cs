using System;
using System.Globalization;
class Program
{
    public static void Main()
    {
        Console.WriteLine("Enter a positive integer ");
        int N = Convert.ToInt32(Console.ReadLine());

        if (N >= 0 && N < 20)
        {
            for (int i = 1; i<= N;i++)
            {
                for (int j=1; j<=N;j++)
                {
                    Console.Write(i + j -1 + " ");
                    
                }
                Console.WriteLine();
            }
        } else
        {
            Console.WriteLine("INVALID INPUT: Write a positive integer");
            
        }

    }
}