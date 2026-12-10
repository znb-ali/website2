using System;
using _50_program;

class Program
{
    public static void Main()
    {
        car c1;
        c1 = new car("toyota","corolla","2019");
        Console.WriteLine(c1.printdetails());
    }
}
