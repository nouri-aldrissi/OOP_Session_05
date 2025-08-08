using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.InternalInterface
{
    internal class Airplane : Vehicle, IMoveOnGround, IMoveOnAir
    {
       void IMoveOnGround.Bacward()
        {
            Console.WriteLine(" MoveOnGround Bacward");
        }

        void IMoveOnAir.Bacward()
        {
            Console.WriteLine(" IMoveOnAir Bacward");
        }

        void IMoveOnGround.Forward()
        {
            Console.WriteLine(" IMoveOnGround Forward");
        }

        void IMoveOnAir.Forward()
        {
            Console.WriteLine(" IMoveOnAir Forward");
        }

        void IMoveOnGround.Left()
        {
            throw new NotImplementedException();
        }

        void IMoveOnAir.Left()
        {
            throw new NotImplementedException();
        }

        void IMoveOnGround.Right()
        {
            throw new NotImplementedException();
        }

        void IMoveOnAir.Right()
        {
            throw new NotImplementedException();
        }
    }
}
