using System;


namespace OutputParameters_2
{
    class Output_Param_2
    {
        static void Main(string[] args)
        {
            OperationsOnNmb nmb = new OperationsOnNmb();
            int a, b;
            nmb.GetValues_2(out a, out b);
            Console.WriteLine("The value of variable a after calling the method: {0}", a);
            Console.WriteLine("The value of variable b after calling the method: {0}", b);
            Console.ReadLine();

        }
        class OperationsOnNmb
        {
            public void GetValues_2(out int x, out int y)
            {
                Console.WriteLine("Enter first number: ");
                x=Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter second number: ");
                y=Convert.ToInt32(Console.ReadLine());
            }
        }


    }
   
}
