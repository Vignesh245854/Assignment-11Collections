using ConsoleAppRealEstate.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateManagementApp.Model
{
    //Copany class that manages the real estate business
    public class RealEstateCompany
    {
        public string Name { get; set; }
        public string Owner { get; set; }
        public string TaxId { get; set; }

        //object Oriented Model
        private List<Employee> employees;
        private List<Estate> estatesForSale;

        //contstructor
        public RealEstateCompany(string name, string owner, string taxId)
        {
            Name = name;
            Owner = owner;
            TaxId = taxId;
            employees = new List<Employee>();
            estatesForSale = new List<Estate>();
        }
        //Add Employee
        public void AddEmployee(Employee employee)
        {
            employees.Add(employee);
        }
        //Display Employee
        public void DisplayEmployees()
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("No Employees yet");
            }
            else
            {
                foreach (var employee in employees)
                {
                    employee.DisplayIOnfo();
                }
            }
        }
        //Add Estate

        public void AddEstate(Estate estate)
        {
            estatesForSale.Add(estate);
        }
        //Display Estate
        public void DisplayAllEstate()
        {
            if (estatesForSale.Count == 0)
            {
                Console.WriteLine("No estate available");
            }
            else
            {
                //foreach (var estate in estatesForSale
                //{
                //estate.DisplayDetails();
                //}
                for (int i = 0; i < estatesForSale.Count; i++)
                {
                    estatesForSale[i].DisplayDetails();
                }
            }

        }

        //Display company Info
        public void DisplayCompanyInfo()
        {
            Console.WriteLine("\n---- Company Information ----");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Owner: {Owner}");
            Console.WriteLine($"Tax Id: {TaxId}");
            Console.WriteLine($"Number of Employees: {employees.Count}");
            Console.WriteLine($"Estates for Sale: {estatesForSale.Count}");

        }
    }
}