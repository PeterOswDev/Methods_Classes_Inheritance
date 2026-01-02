using System;
using System.Runtime.CompilerServices;
namespace Classes
{
    class Program_Classes 
    {
        static void Main(string[] args) 
        {
            Box box1 = new Box();
            Box box2 = new Box();
            box1.Length = 5.5;
            box1.Height = 6.0;
            box1.Width = 3.0;

            box2.Length = 3.5;
            box2.Height = 2.0;
            box2.Width = 1.0;

            double volume1 = box1.CountVolume(box1.Length, box1.Width, box1.Height);
            Console.WriteLine("Volume of Box1: {0} " , volume1);

            double volume2 = box2.CountVolume(box2.Length, box2.Width, box2.Height);
            Console.WriteLine("Volume of Box2: {0} ", volume2);
            Console.ReadKey();


        }


    }

    class Box
    {
        public double Length;
        public double Width;
        public double Height;
        public double CountVolume( double l, double w, double h)
        {
            return l * w * h;
        }
    }




}
    
