using System;

namespace Operators
{
    class Program
    {
        static void Main(string[] args)
        {
            //Logical Operators
            // && (AND)
            // || (OR)
            Console.WriteLine("What's the temperature outside: (C)");
            double temp = Convert.ToDouble(Console.ReadLine());

            if (temp >= 10 && temp <= 25)
            {
                Console.WriteLine("It is warm Outside");
            }
            else if (temp <= -50 || temp >= 50)
            {
                Console.WriteLine("Do not go Outside");
            }
            
        }
    }
}
            
            


