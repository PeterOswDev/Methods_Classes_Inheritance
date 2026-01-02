using System;
using System.Drawing;


namespace Inheritance_exercise_1
{
    class Program_Inheritance 
    {
        static void Main(string[] args) 
        {
            myRectangle myrect = new myRectangle();
            myrect.setWidth(4);
            myrect.setHeight(5);
            Console.WriteLine("Area of Rectangle: {0} " , myrect.getMyArea());



        }

    }


    class  Shape
    {
        protected int width;
        protected int height;
        public void setHeight(int h)
        {
            height = h;
        }
        public void setWidth(int w)
        {
            width = w;
        }

    }
    class myRectangle : Shape
    {
        public int getMyArea()
        {
            return (width * height);
        }
    }

}
