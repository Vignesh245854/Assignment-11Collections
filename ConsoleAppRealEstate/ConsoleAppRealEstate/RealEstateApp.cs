using ConsoleAppRealEstate.Model;
using EstateManagementApp.Model;
using System.Data.Common;

namespace ConsoleAppEmployeeManagement
{
    public class RealEstateApp
    {

        //Enum for furnotute status
        //better saet than bolean
        public enum FurnitureStatus
        {
            Unfurnished,//no furniture
            SemiFurnished,  //Basic furniture only
            FullyFurnished //Complete furniture package
        }
        static void Main(string[] args)
        {
            //Display information and number of employee and estae for sales
            RealEstateCompany company = new RealEstateCompany(
                "Luxury Estate Intenational",
                "John Britts",
                "GST 98745-65987");
            
            //Add Employee
            //Get input from te user for employee
            //Here need to validate the input and pass it to anonymous object
            company.AddEmployee(new ConsoleAppRealEstate.Model.Employee("sarah","senior Developer",12));
            company.AddEmployee(new ConsoleAppRealEstate.Model.Employee("safari", "Developer", 12));
            company.AddEmployee(new ConsoleAppRealEstate.Model.Employee("sunder", "Junior Developer", 12));


            //Add Estate
            //apartment with ENUM furniture status
            company.AddEstate(new Apartment(
                120.5,400,"Sky Tower,500 Luxury Ave",
                5,true, FurnitureStatus.FullyFurnished));

            company.AddEstate(new Apartment(
                area: 75.0,
                pricePerSqm: 3200,
                location: "city Heights,13 Urban St",
                floorNumber : 8,
                hashElevator : true,
                furnitureStatus: FurnitureStatus.SemiFurnished
                ));
            

            //Display company information
            company.DisplayCompanyInfo();
            //Employee Details
            company.DisplayEmployees();
            //Estate Details
            company.DisplayAllEstate();
            




            Console.WriteLine("press any key to continue...");
            Console.ReadKey();
        }
    }
}