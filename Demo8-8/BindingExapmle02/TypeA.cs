using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo8_8.BindingExapmle02
{
    internal class TypeA
    {
        public int A { get; set; }
        public TypeA(int a)
        {
            A= a;
        }

        public void MyFun01()
        {
            Console.WriteLine("I am TypeA [Base]");
        }

        public virtual void MyFun02()
        {
            Console.WriteLine($"TypeA : A = {A}");
        }
    }
}
