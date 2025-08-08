using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.InternalInterface
{
    internal class Car : Vehicle, IMoveOnGround
    {
       public void Bacward()
        {
            Console.WriteLine("Move ON Bacward");
        }

        public void Forward()
        {
            Console.WriteLine("Move ON Forward");
        }

        public void Left()
        {
            Console.WriteLine("Move ON Left");
        }

        public void Right()
        {
            Console.WriteLine("Move ON Right");
        }
    }
}
