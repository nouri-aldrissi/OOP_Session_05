using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.InternalInterface
{
    internal interface IMoveOnGround
    {
        public void Bacward();
        public void Forward();
        public void Left();
        public void Right();

    }
}
