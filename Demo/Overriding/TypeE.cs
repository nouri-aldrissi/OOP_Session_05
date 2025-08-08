using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Overriding
{
    internal class TypeE : TypeD
    {
        #region Properties
        public int E { get; set; }
        #endregion
        public TypeE(int a, int b, int c, int d, int e) : base(a, b, c, d)
        {
            E = e;
        }
        public new void MyFun01()
        {
            Console.WriteLine("I am TypeE");
        }
        public virtual new void MyFun02()
        {
            Console.WriteLine($"TypeE => A = {A} B = {B} C = {C}  D = {D} E = {E}");
        }
    }
}
