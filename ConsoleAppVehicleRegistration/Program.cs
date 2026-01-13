using ConsoleAppVehicleRegistration.Model;

namespace ConsoleAppVehicleRegistration
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            // Create the VehicleRegistration object
            VehicleRegistration registration = new VehicleRegistration();

            // Create some vehicles
            Vehicle vehicle1 = new Vehicle("ABC123", "Toyota", "Camry", 2020);
            Vehicle vehicle2 = new Vehicle("ABC789", "Honda", "Civic", 2022);

            // Register the vehicles
            registration.RegisterVehicle(vehicle1);
            registration.RegisterVehicle(vehicle2);

            // Retrieve and display vehicle by license number
            Console.WriteLine("\nEnter license number to search for vehicle:");
            string searchLicenseNumber = Console.ReadLine();

            //search the vehicleby llicence number 
            Vehicle foundVehicle = registration.GetVehicleByLicenseNumber(searchLicenseNumber);

            if (foundVehicle != null)//check wheather it is nulll if not enter t enters
            {
                Console.WriteLine("\nVehicle Details:");
                foundVehicle.DisplayDetails();
            }
        }
    }
}