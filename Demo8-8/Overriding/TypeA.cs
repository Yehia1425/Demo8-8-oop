using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo8_8.Overriding
{
    internal class TypeA
    {
        #region properties
        public int A { get; set; }
        #endregion

        #region Constructors
        public TypeA(int a)
        {
            A = a;
        }
        #endregion

        #region Methods
        //non virtual
        public void MyFun01()
        {
            Console.WriteLine("This is MyFun01 from base,I am Base ");
        }

        public virtual void MyFun02()
        {
            Console.WriteLine($"This is MyFun02 from base,TypeA-A:{A} ");
        }


        #endregion
    }
}
