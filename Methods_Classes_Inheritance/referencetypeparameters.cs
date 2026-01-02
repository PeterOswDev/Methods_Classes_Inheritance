using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using valuemethods;

namespace ReferenceParameters
{
    class ProgramReferenceTypeParameters 
    {
        static void Main(string[] args)
        {
            operationsOnNumbers oon = new operationsOnNumbers();
            int a = 100;
            int b = 200;
            Console.WriteLine("Default value a: {0}", a);
            Console.WriteLine("Default value b: {0}", b);
            oon.ChangeTheOrder(ref a, ref b);
            Console.WriteLine("Changed value a: {0}", a);
            Console.WriteLine("Changed value b: {0}", b);
            Console.ReadKey();



        }


    }

    class operationsOnNumbers
    {
        public void ChangeTheOrder(ref int x, ref int y)
        {

            int temporary;
            temporary = x;
            x = y;
            y = temporary;
        
        
        }
    }
        
    

   
    
}
