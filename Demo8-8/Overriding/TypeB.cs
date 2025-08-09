using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo8_8.Overriding
{
    internal class TypeB:TypeA
    {
        #region Properties
        public int B { get; set; }

        #endregion

        #region Constructor
        public TypeB(int a, int b) : base(a)
        {
            B = b;
        }
        #endregion

        #region Method
        //Using keyWord "new " to hide inherited member TypeA.MyFun01() "Masking"| "method Hiding"
        public new void MyFun01()
        {
            Console.WriteLine("This is my fun02 from derived and I am Child ");
        }

        //Using KeyWord "Override " to override inherited member TypeA.MyFun02()
        //TypeA .MyFun () Must be marked as virtual method && non private in first apperanece 
        public override void MyFun02()
        {
            Console.WriteLine($"This is my Fun02 From derived , TypeB -A:{A},B:{B}");
        }
        #endregion
    }
}
