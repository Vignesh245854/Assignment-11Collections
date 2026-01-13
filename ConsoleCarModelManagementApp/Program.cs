using ConsoleCarModelManagementApp.Model;
using ConsoleCarModelManagementApp.Model.Resources;

namespace ConsoleCarModelManagementApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Manufacturers
            Manufacturer bosch = new Manufacturer(
                "Bosch_TOOLS", "Germany", "hitler, Germany", "49711400", "49711401");

            Manufacturer continental = new Manufacturer(
                "Continental_GT", "Germany", "Hitler, Germany", "49511938", "49511939");

            // Car models
            CarModel mercedesC320 = new CarModel("Mercedes", "C320", 2008);
            CarModel bmw320 = new CarModel("BMW", "320i", 2010);
            CarModel audiA4 = new CarModel("Audi", "A4", 2009);

            // Auto parts
            AutoPart brakePads = new AutoPart(
                "BP001", "Brake Pads", "Suspension",
                50m, 85m, bosch);

            brakePads.AddCompatibleCar(mercedesC320);
            brakePads.AddCompatibleCar(bmw320);

            AutoPart oilFilter = new AutoPart(
                "OF101", "Oil Filter", "Engine",
                10m, 18m, continental);

            oilFilter.AddCompatibleCar(mercedesC320);
            oilFilter.AddCompatibleCar(audiA4);

            // Store
            Store store = new Store();
            store.AddPart(brakePads);
            store.AddPart(oilFilter);

            // Demonstration
            Console.WriteLine("AUTO PARTS STORE INVENTORYn");
            store.DisplayAllParts();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
