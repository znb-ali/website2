using System;

class Program
{
    public static void Main()
    {
        int count = 0;
        int toys = 0;
        int stationary = 0;
        int sweets = 0;
        int cards = 0;
        int fdigit;
        int[] array = new int[10];

        for (int i = 0; i < 10; i++)
        {
            if (array[i] <= 100 || array[i] >= 999)
            {
                Console.WriteLine("item digit code");
                array[i] = int.Parse(Console.ReadLine());
            }
            else
            {
                Console.WriteLine("code should be of length 0 - 3");   
            }

        }
        for (int i = 0; i < 3; i++)
        {
            fdigit = array[i] / 100;
            if (fdigit == 0)
            {
                cards++;
            }
            else if (fdigit == 1)
            {
                sweets++;
            }
            else if (fdigit == 2)
            {
                stationary++;
            }
            else if (fdigit == 3)
            {
                toys++;
            }
            Console.WriteLine(array[i]);

        }
        Console.WriteLine("Cards: " + cards);
        Console.WriteLine("Sweets: " + sweets);
        Console.WriteLine("Stationary: " + stationary);
        Console.WriteLine("Toys: " + toys);

    }
}