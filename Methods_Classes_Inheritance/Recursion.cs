using System;
namespace Methods
{
    class Program_Recursion
    {
        static void Main(string[] args) 
        {
            Factorial f1 = new Factorial();
            Console.Write("Factorial of 6 is: {0}", f1.CalculateTheFactorial(6));
            Console.ReadKey();
        }
        class Factorial 
        {
            public int CalculateTheFactorial(int n) 
            {
                int result;
                if ((n == 1))
                    return 1;
                else
                {
                    result = n * CalculateTheFactorial(n - 1) ;
                    return result;
                }
               
            }
        }
    }

}
