using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Overriding
{
    internal class TypeC : TypeB
    {
        #region Properties
          public int C { get; set; }

        public TypeC(int a, int b, int c) : base(a, b)
        {
            C = c;
        }

        public new void MyFun01()
        {
            Console.WriteLine("I am TypeC");
        }

        public override void MyFun02()
        {
            Console.WriteLine($"TypeC - C = A = {A} B = {B}  C = {C}");
        }
        #endregion
    }
}
