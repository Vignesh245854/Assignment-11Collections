using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleAppEmployeeManagement.RealEstateApp;

namespace EstateManagementApp.Model
{
    public class Apartment : Estate
    {
        public int FloorNumber { get; set; }
        public bool HasElevator { get; set; }
        //enum instad of boolean
        public FurnitureStatus FurnitureStatus { get; set; }
        //constructor
        public Apartment(double area, decimal pricePerSqm, string location,
            int floorNumber, bool hashElevator, FurnitureStatus furnitureStatus) : base(area, pricePerSqm, location)
        {
            FloorNumber = floorNumber;
            HasElevator = hashElevator;
            FurnitureStatus = furnitureStatus;
        }


        public override void DisplayDetails()
        {
            Console.WriteLine("====apartment Details====");
            base.DisplayBasicInfo();
            Console.WriteLine($"Floor:{FloorNumber}");
            Console.WriteLine($"Elevator:{(HasElevator ? "yes" : "NO")}");
            Console.WriteLine($"Furniture:{FurnitureStatus}");//Enum Dipsplayed
        }


    }
}