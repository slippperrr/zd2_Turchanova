using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktika_2_Turchanova
{
    public class Product
    {

        public decimal Price { get; set; }
        public string Name { get; set; }
        public Product(string Name, decimal Price)
        {
            this.Name = Name;
            this.Price = Price;
        }

        //Строка с наименованием и ценой товара
        public string GetInfo()
        {
            return $"Наименование: {Name}; Цена: {Price} руб.";
        }
        public override bool Equals(object obj)
        {
            if (obj is Product other)
            {
                return this.Name == other.Name && this.Price == other.Price;
            }
            return false;
        }


        public override int GetHashCode()
        {
            return (Name?.GetHashCode() ?? 0) ^ Price.GetHashCode();
        }
    }
}
