using ConsoleCarModelManagementApp.Model.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleCarModelManagementApp.Model
{
    public class Store
    {
        private List<AutoPart> parts = new List<AutoPart>();

        public void AddPart(AutoPart part)
        {
            parts.Add(part);
        }

        public void DisplayAllParts()
        {
            foreach (var part in parts)
            {
                Console.WriteLine(part);
                Console.WriteLine($"  Manufacturer: {part.Manufacturer}");
                Console.WriteLine($"  Profit: {part.GetProfit():C}");
                Console.WriteLine("  Compatible cars:");

                foreach (var car in part.CompatibleCars)
                {
                    Console.WriteLine($"    - {car}");
                }

                Console.WriteLine();
            }
        }
    }
}