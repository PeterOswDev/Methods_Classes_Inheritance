using System;

namespace valuemethods
{
    class Program_valueMethod
    {
        static void Main(string[] args)
        {
            OperationsOnNumbers on = new OperationsOnNumbers();
            int a = 100;
            int b = 200;
            Console.WriteLine("Default value a: {0}", a);
            Console.WriteLine("Default value b: {0}", b);
            on.ChangeTheOrder(a, b);
            Console.WriteLine("Changed value a: {0}", a);
            Console.WriteLine("Changed value b: {0}", b);
            Console.ReadKey();

        }
    }
    class OperationsOnNumbers()
    {
        public void ChangeTheOrder(int x, int y)
        {
            int temporary;
            temporary = x;
            x = y;
            y = temporary;

        }

    }
}
