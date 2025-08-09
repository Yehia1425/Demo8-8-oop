using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo8_8.Binding
{
    internal class Employee
    {
        #region Properties
        public int Id { get; set; }
        public string? Name { get; set; }

        public int Age { get; set; }
        #endregion

        //non virtual method
        public void GetEmployeeType()
        {
            Console.WriteLine("I am Employee");
        }

        //Marked as virtual
        public virtual void GetEmployeeData()
        {
            Console.WriteLine($"Data : Id:{Id} , Name:{Name} , Age:{Age}");
        }



    }
}
