using ConsoleAppEncapsulationDemEmployee.Model;

namespace ConsoleAppEncapsulationDemEmployee
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee employeeOnce = new Employee();
            employeeOnce.EmployeeId = 1001;
            Console.WriteLine(employeeOnce.ToString());

            Console.ReadKey();
        }
    }
}
