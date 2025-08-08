using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.InternalInterface
{
    internal interface IType
    {
        // 1. sigature of the property
        public int MyProperty { get; set; }

        // 2. signature of the method
        public void MyMethod();

        // 3. Default implementation of the method [ C# 8.0 and later]
        private void  Print()
        {
            Console.WriteLine("Hello interface");
        }
    }
}
