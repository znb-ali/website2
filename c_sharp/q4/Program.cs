using System;

class Program
{
    public static void Main()
    {
        int n;
        int smallest, largest;

        Console.WriteLine("How many numbers do you want to enter?");
        n = Convert.ToInt32(Console.ReadLine());

        if (n > 0)
        {
            Console.WriteLine("Enter number 1:");
            n = Convert.ToInt32(Console.ReadLine());

            smallest = n;
            largest = n;

            for (int i = 2; i <= n; i++)
            {
                Console.WriteLine("Enter number " + i + ":");
                n = Convert.ToInt32(Console.ReadLine());

                if (n < smallest)
                {
                    smallest = n;
                }

                if (n > largest)
                {
                    largest = n;
                }
            }
            Console.WriteLine("Smallest = " + smallest);
            Console.WriteLine("Largest = " + largest);
        }
        else
        {
            Console.WriteLine("Invalid Input");
        }
    }
}