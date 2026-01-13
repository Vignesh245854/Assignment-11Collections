using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppEncapsulationDemEmployee.Model
{
    internal class Employee
    {

        private int employeeId;
        private string name;
        private double salary;

        //default constructor
        public Employee()
        {


        }

        //parameterized constructor
        public Employee(int _employeeId,string _name, double _salary)
        {
            this.employeeId = _employeeId;
            this.name = _name;
            this.salary = _salary;

        }

        //Encapsulation 
        //employeeeid
        public int EmployeeId
        {
            //read

            get { return employeeId; }

            //write

            set {
                if (value < 0)
                    employeeId = value;
                else
                    Console.WriteLine("Invalid Employee ID it must be positive");
            }

        }

        //public override string? ToString()
        //{
        //    return $"Employee Id: {this.employeeId}";
        //}

        //name
        public string Name
        {
            get { return name; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Name cannot be null or empty");
                else
                    name = value;

            }
        }

        //salary
        public double Salary
        {
            get { return salary; }
            set
            {
                if (value >= 10000)
                    salary = value;
                else
                    Console.WriteLine("Salary must be at least 10,000");

            }
        }

    }
}
