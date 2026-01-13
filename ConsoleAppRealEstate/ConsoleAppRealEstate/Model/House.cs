using EstateManagementApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleAppEmployeeManagement.RealEstateApp;

namespace ConsoleAppRealEstate.Model
{
    public class House : Estate
    {
        public int FloorNumber { get; set; }
        
        //developed area
        public double DevelopedArea { get; set; }

        public double UnDevelopedArea { get; set; }
        public FurnitureStatus FurnitureStatus { get; set; }
        //constructor
        public House(double area, decimal pricePerSqm, string location,double developedArea,double undevelopedArea,
            int floorNumber, FurnitureStatus furnitureStatus) : base(area, pricePerSqm, location)
        {
            FloorNumber = floorNumber;
            FurnitureStatus = furnitureStatus;
            UnDevelopedArea = undevelopedArea;
            DevelopedArea = developedArea;
        }


        public override void DisplayDetails()
        {
            Console.WriteLine("====House Details====");
            base.DisplayBasicInfo();
            Console.WriteLine($"Floor:{FloorNumber}");
            Console.WriteLine($"Furniture:{FurnitureStatus}");
            Console.WriteLine($"Available: {IsAvailable} ");
            Console.WriteLine($"Undeveloped Area: {UnDevelopedArea} ");
            Console.WriteLine($"Devaloped Area: {DevelopedArea} ");


        }


    }
}