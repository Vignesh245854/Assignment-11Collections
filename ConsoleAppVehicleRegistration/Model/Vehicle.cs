using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppVehicleRegistration.Model
{
    public class Vehicle//public class
    {
        public string LicenseNumber { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        // Constructor
        public Vehicle(string licenseNumber, string make, string model, int year)
        {
            
            LicenseNumber = licenseNumber;
            Make = make;
            Model = model;
            Year = year;
        }

        // Method to display vehicle details
        public void DisplayDetails()
        {
            Console.WriteLine($"License Number: {LicenseNumber}");
            Console.WriteLine($"Make: {Make}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Year: {Year}");
        }
    }

    public class VehicleRegistration
    {
        // A dictionary to store Vehicle objects with license number as the key
        private Dictionary<string, Vehicle> vehicleRegistry = new Dictionary<string, Vehicle>();

        // Method to add a vehicle to the registration
        public void RegisterVehicle(Vehicle vehicle)
        {
            if (!vehicleRegistry.ContainsKey(vehicle.LicenseNumber))//if not in the containkey
            {
                vehicleRegistry.Add(vehicle.LicenseNumber, vehicle);
                Console.WriteLine($"Vehicle with license number {vehicle.LicenseNumber} added successfully.");
            }
            else//if it is already exists
            {
                Console.WriteLine($"A vehicle with license number {vehicle.LicenseNumber} already exists.");
            }
        }

        // Method to retrieve a vehicle by its license number
        public Vehicle GetVehicleByLicenseNumber(string licenseNumber)
        {
            if (vehicleRegistry.ContainsKey(licenseNumber))//checks if it is in the vehicleregister
            {
                return vehicleRegistry[licenseNumber];//if it is return it
            }
            else
            {
                Console.WriteLine($"No vehicle found with license number {licenseNumber}.");//IF else 
                    return null;//return null
            }
        }
    }
}