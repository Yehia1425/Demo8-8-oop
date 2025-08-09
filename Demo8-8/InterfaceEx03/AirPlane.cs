using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo8_8.InterfaceEx03
{
    internal class AirPlane : Vachile, IMoveOnGround, IMoveOnAir
    {
        //Implemented Implicitly
        void IMoveOnGround.Backward()
        {
            Console.WriteLine("Air Plane Move Backward On Ground ");
        }

        void IMoveOnAir.Backward()
        {
            Console.WriteLine("Air Plane Move Backward On Air ");
        }

        void IMoveOnGround.Forward()
        {
            Console.WriteLine("Air Plane Move Forward On Ground ");
        }

        void IMoveOnAir.Forward()
        {
            Console.WriteLine("Air Plane Move Forward On Air ");
        }

        void IMoveOnGround.Left()
        {
            Console.WriteLine("Air Plane Move Left On Ground ");
        }

        void IMoveOnAir.Left()
        {
            Console.WriteLine("Air Plane Move Left On Air ");
        }

        void IMoveOnGround.Right()
        {
            Console.WriteLine("Air Plane Move Right On Ground ");
        }

        void IMoveOnAir.Right()
        {
            Console.WriteLine("Air Plane Move Right On Air ");
        }
    }
}
