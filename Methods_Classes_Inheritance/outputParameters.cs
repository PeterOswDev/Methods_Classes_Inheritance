using System;


namespace Output_Parameters
{
    class OutputClass_Parameters
    {
        static void Main(string[] args)
        {

            OperationsOnNumbers_Out oon_out = new OperationsOnNumbers_Out();
            int a = 150;
            Console.WriteLine("Default value a: {0}", a);
            oon_out.TakeTheValue_Out(out a);
            Console.WriteLine("Changed value a: {0}", a);
            Console.ReadKey();
        }

        class OperationsOnNumbers_Out
        {
            public void TakeTheValue_Out(out int x)
            {
                int temporary = 5;
                x = temporary;
            }
        }
    }
}













    
    

