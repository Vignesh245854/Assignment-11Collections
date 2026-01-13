using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleCarModelManagementApp.Model.Resources
{
    public class AutoPart
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public Manufacturer Manufacturer { get; set; }
        public List<CarModel> CompatibleCars { get; set; }

        public AutoPart(string code, string name, string category,
                        decimal purchasePrice, decimal salePrice,
                        Manufacturer manufacturer)
        {
            Code = code;
            Name = name;
            Category = category;
            PurchasePrice = purchasePrice;
            SalePrice = salePrice;
            Manufacturer = manufacturer;
            CompatibleCars = new List<CarModel>();
        }

        public void AddCompatibleCar(CarModel car)
        {
            CompatibleCars.Add(car);
        }

        public decimal GetProfit()
        {
            return SalePrice - PurchasePrice;
        }

        public override string ToString()
        {
            return $"{Name} [{Code}] - {Category}, Sale Price: {SalePrice:C}";
        }
    }
}