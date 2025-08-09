using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo8_8.Binding
{
    internal class SpecialEmployee:Employee
    {
        #region properties
        public int Bouns { get; set; }
        #endregion


        public SpecialEmployee(int id, string? name, int age, decimal salary ,int bouns)
        {
            Id = id;
            Name = name;
            Age = age;
            Bouns = bouns;

        }
        public new void GetEmployeeType()
        {
            Console.WriteLine("I am Special Employee");
        }

        public override void GetEmployeeData()
        {
            Console.WriteLine($"Data : Id= {Id}, Name={Name}, Age={Age} ");
        }

    }
}
