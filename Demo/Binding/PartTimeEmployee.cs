using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    internal class PartTimeEmployee : Employee
    {
        #region TimeEmployee
        public decimal HourRate { get; set; }
        public decimal CountOfHours { get; set; }
        #endregion


        #region Constructors
        public PartTimeEmployee(int id, string name, int age, decimal hourRate, decimal countOfHours) 
        {
            Id = id;
            Name = name;
            Age = age;
            HourRate = hourRate;
            CountOfHours = countOfHours;
        }
        #endregion

        #region Methods
        public new void GetEmployeeType()
        {
            Console.WriteLine("I am PART Time Employee");
        }

       public override void GetEmployeeDate()
        {
            Console.WriteLine($"Part Time Employee = Id: {Id}, Name: {Name}, Age: {Age}, Hour Rate: {HourRate}, Count Of Hours: {CountOfHours}");
        }
        #endregion
    }

}

