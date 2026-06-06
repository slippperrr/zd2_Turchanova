using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktika_2_Turchanova
{
    public class Shop
    {
        // Словарь для хранения товаров и их количества
        private Dictionary<Product, int> products;

        // Прибыль магазина
        private decimal profit;

        public Shop()
        {
            products = new Dictionary<Product, int>();
            profit = 0;
        }

        // Свойство для получения прибыли магазина
        public decimal Profit => profit;

        // Получает количество товаров в магазине
        public int ProductCount => products.Count;

        // Добавляет товар с указанным количеством в магазин
        public void AddProduct(Product product, int count)
        {
            if (products.ContainsKey(product))
            {
                products[product] += count;
            }
            else
            {
                products.Add(product, count);
            }
        }

        // Создает новый товар и добавляет его в магазин
        public void CreateProduct(string name, decimal price, int count)
        {
            Product product = new Product(name, price);
            AddProduct(product, count);
        }

        // Возвращает строку со всеми товарами в магазине
        public string GetAllProductsInfo()
        {
            if (products.Count == 0)
            {
                return "Список продуктов пуст.";
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Список продуктов:");
            foreach (var product in products)
            {
                sb.AppendLine($"{product.Key.GetInfo()}; Количество: {product.Value}");
            }
            return sb.ToString();
        }

        // Продажа одного товара по объекту Product
        public bool Sell(Product product)
        {
            if (products.ContainsKey(product) && products[product] > 0)
            {
                products[product]--;
                profit += product.Price;
                return true;
            }
            return false;
        }

        // Перегрузка метода Sell - продажа товара по имени
        public bool Sell(string productName)
        {
            Product toSell = FindByName(productName);
            if (toSell != null)
            {
                return Sell(toSell);
            }
            return false;
        }

        // Продажа нескольких товаров
        public bool SellMultiple(string productName, int count)
        {
            if (count <= 0)
            {
                return false;
            }

            Product toSell = FindByName(productName);
            if (toSell == null)
            {
                return false;
            }

            if (!products.ContainsKey(toSell) || products[toSell] < count)
            {
                return false;
            }

            products[toSell] -= count;
            profit += toSell.Price * count;
            return true;
        }

        // Поиск товара по наименованию
        public Product FindByName(string name)
        {
            foreach (var product in products.Keys)
            {
                if (product.Name == name)
                {
                    return product;
                }
            }
            return null;
        }

        // Получение информации о конкретном товаре
        public string GetProductInfo(string productName)
        {
            Product product = FindByName(productName);
            if (product != null && products.ContainsKey(product))
            {
                return $"{product.GetInfo()}; Количество: {products[product]}";
            }
            return $"Товар \"{productName}\" не найден.";
        }

        // Получение прибыли магазина (без параметров)
        public decimal GetProfit()
        {
            return profit;
        }

        // Перегрузка метода - получение прибыли за период
        public decimal GetProfit(string period)
        {
            // Упрощенная демо-реализация
            if (period == "сегодня")
                return profit * 0.1m;
            else if (period == "неделя")
                return profit * 0.5m;
            else if (period == "месяц")
                return profit * 0.8m;
            else
                return profit;
        }

        // Получение информации о прибыли
        public string GetProfitInfo()
        {
            return $"Прибыль магазина: {profit:F2} руб.";
        }

        // Получение общей стоимости всех товаров на складе
        public string GetInventoryValue()
        {
            decimal totalValue = 0;
            foreach (var product in products)
            {
                totalValue += product.Key.Price * product.Value;
            }
            return $"Общая стоимость всех товаров на складе: {totalValue:F2} руб.";
        }
    }
}