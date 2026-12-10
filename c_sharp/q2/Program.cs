using System;
 class Program
{
    public static void Main()
    {
        int result;
        Console.WriteLine("Enter score ");
        int score = Convert.ToInt32(Console.ReadLine());

        if (score >= 1 && score <=3 )
        {
        result= score * 10;
        Console.WriteLine(result);
        }

        if (score >= 4 && score <=6 )
        {
        result = score * 100;
        Console.WriteLine(result);

        }
        if (score >= 7 && score <=9 )
        {
        result = score * 1000;
        Console.WriteLine(result);

        }
        if (score == 0 || score >= 9 )
        {
            Console.WriteLine("ERROR");
        }
        
           }

}