using System;
namespace Mohirdev._1
{
    internal class second
    {
        static void Main(string[] args)
        {
            int x = 10;
            int y = 15;

            string result;

            if (x > y) result = "x is greater than y";
            else if (x < y) result = "x is less than y";
            else if (x == y) result = "x is equal to y";
            else result = "x and y are not comparable";

            Console.WriteLine(result);
        }
    }
}
