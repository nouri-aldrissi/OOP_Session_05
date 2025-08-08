using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP05.All_Interface
{
    internal interface IRectangle : IShape
    {
      public double Width { get; set; }
      public double Height { get; set; }
    }

}
