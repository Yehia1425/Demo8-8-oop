using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo8_8.Binding
{
    internal class PartTimeEmployee:Employee
    {
        #region Propeties
        public int CountOfHours {  get; set; }
        public decimal HourRate { get; set; }
        #endregion

        public PartTimeEmployee(int id, string? name, int age, int countOfHours, decimal hourRate)
        {
            Id = id;
            Name = name;
            Age = age;
            CountOfHours = countOfHours;
            HourRate = hourRate;
        }


        #region Methods

        public new void GetEmployeeType()
        {
          Console.WriteLine("I am Part Time Employee");
        }
        public override void GetEmployeeData()
        {
            base.GetEmployeeData();
            Console.WriteLine($"Hour Rate:{HourRate},CountOfHours:{CountOfHours}");
        }
        #endregion
    }
}
