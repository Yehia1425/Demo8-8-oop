using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo8_8.Interface
{
    internal interface IType
    {
        //Signature for Property

        public int MyProperty { get; set; }


        //Signature For Methods

        public void MyMethod();


        //Default Implemented method

        public void Print()
        {
            Console.WriteLine("Hello From Default Implemented method");
        }
    }
}
