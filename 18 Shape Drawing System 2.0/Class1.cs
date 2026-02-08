using System;
using System.Collections.Generic;
using System.Text;

namespace Class
{
    namespace Class1
    {
        abstract class Shape
        {
            public abstract void Draw();
        }
        class Circle : Shape
        {
            public override void Draw()
            {
                Console.WriteLine("Drawing a Circle");
            }
        }
        class Rectangle : Shape
        {
            public override void Draw()
            {
                Console.WriteLine("Drawing a Rectangle");
            }
        }
        class Triangle : Shape
        {
            public override void Draw()
            {
                Console.WriteLine("Drawing a Triangle");
            }
        }
    }
}
