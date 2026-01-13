using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateManagementApp.Model
{
    //base class for all types of estates
    //contains common properties for all
    public abstract class Estate
    {
        //Common properties for all estates
        public double Area { get; set; } //in square meters

        public decimal PricePerSqm { get; set; } //price per ssquare meter

        public string Location { get; set; }    //address/area location

        public bool IsAvailable { get; set; } = true;

        //LambdaExpressio
        public decimal TotalPrice => PricePerSqm * (decimal)Area;


        //default consturtor
        public Estate()
        {
        }
        //parameterized constructor
        public Estate(double area, decimal pricePerSqm, string location)
        {
            Area = area;
            PricePerSqm = pricePerSqm;
            Location = location;
        }

        //Basic Information
        public void DisplayBasicInfo()
        {
            Console.WriteLine($"Area: {Area}SQM,Locaton:{Location} ");
            Console.WriteLine($"Price per sqm: ${PricePerSqm},Total:${Location} ");
            Console.WriteLine($"Available: {IsAvailable} ");

        }

        //estateType INFO
        public abstract void DisplayDetails();

    }
}