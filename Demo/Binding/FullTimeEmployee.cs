using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Binding
{
    internal class FullTimeEmployee : Employee
    {
        
        #region Properties
        public decimal Salary { get; set; }

        #endregion

        #region Constructors
        public FullTimeEmployee(int id, string name, int age, decimal salary)
        {
            Id = id;
            Name = name;
            Age = age;
            Salary = salary;
        }
        #endregion

        #region Methods
        public new void GetEmployeeType()
        {
            Console.WriteLine("I am Full Time Employee");
        }

        public override void GetEmployeeDate()
        {
            Console.WriteLine($"Full Time Employee = Id: {Id}, Name: {Name}, Age: {Age}, Salary: {Salary:c}");
        }
        #endregion
    }
}
