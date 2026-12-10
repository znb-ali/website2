using System;

class Program
{
    public static void Main()
    {
        int smallest = int.MaxValue;
        int largest = int.MinValue;

        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Enter number " + i);
            int num = Convert.ToInt32(Console.ReadLine());

            if (num < smallest)
            {
                smallest = num;
            }

            if (num > largest)
            {
                largest = num;
            }
        }

        Console.WriteLine("Smallest number: " + smallest);
        Console.WriteLine("Largest number: " + largest);
    }
}