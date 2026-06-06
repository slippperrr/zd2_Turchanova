using System;
using System.Windows;
using Microsoft.VisualBasic;

namespace Praktika_2_Turchanova
{ 
    public partial class MainWindow : Window
    {
        // Объект магазина для работы с товарами
        private Shop shop;

        public MainWindow()
        {
            InitializeComponent();
            shop = new Shop();
            OutputTextBlock.Text = "ДОБРО ПОЖАЛОВАТЬ В МАГАЗИН ТУРЧАНОВОЙ\n\n";
                                  
        }

        // Добавляет текст в окно вывода и прокручивает вниз
        private void AppendToOutput(string message)
        {
            OutputTextBlock.Text += message + "\n";
            MainScrollViewer?.ScrollToEnd();
        }

        // Добавляет разделительную линию в вывод
        private void AddSeparator()
        {
            AppendToOutput(new string('─', 50));
        }

        // Обработчик: создание нового товара
        private void CreateProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Запрашиваем название товара
                string name = Interaction.InputBox("Введите наименование товара:", "Создание товара", "");
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Название товара не может быть пустым!", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Запрашиваем цену товара
                string priceStr = Interaction.InputBox("Введите цену товара (руб.):", "Создание товара", "0");
                if (!decimal.TryParse(priceStr, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Цена должна быть положительным числом!", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Запрашиваем количество товара
                string countStr = Interaction.InputBox("Введите количество товара:", "Создание товара", "1");
                if (!int.TryParse(countStr, out int count) || count <= 0)
                {
                    MessageBox.Show("Количество должно быть положительным целым числом!", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Добавляем товар в магазин
                shop.CreateProduct(name, price, count);

                // Выводим информацию о добавленном товаре
                AppendToOutput($" Товар \"{name}\" добавлен!");
                AppendToOutput($"   Количество: {count} шт., Цена: {price:F2} руб.");
                AddSeparator();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // отображение всех товаров в магазине
        private void ShowAllProducts_Click(object sender, RoutedEventArgs e)
        {
            AddSeparator();
            AppendToOutput(shop.GetAllProductsInfo());
            AddSeparator();
        }
        //поиск товара по наименованию
        private void FindProduct_Click(object sender, RoutedEventArgs e)
        {
            string name = Interaction.InputBox("Введите наименование товара для поиска:", "Поиск товара", "");
            if (!string.IsNullOrWhiteSpace(name))
            {
                AddSeparator();
                AppendToOutput($"Результат поиска: {shop.GetProductInfo(name)}");
                AddSeparator();
            }
        }

        // продажа одного товара
        private void SellProduct_Click(object sender, RoutedEventArgs e)
        {
            string name = Interaction.InputBox("Введите наименование товара для продажи:", "Продажа товара", "");
            if (!string.IsNullOrWhiteSpace(name))
            {
                try
                {
                    // Находим товар по имени
                    Product product = shop.FindByName(name);
                    if (product != null)
                    {
                        // Подтверждение продажи
                        var result = MessageBox.Show(
                            $"Продать товар \"{name}\" за {product.Price:F2} руб.?",
                            "Подтверждение продажи",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            shop.Sell(name);
                            AppendToOutput($"Продан товар \"{name}\" на сумму {product.Price:F2} руб.");
                            AppendToOutput($"   Остаток: {shop.GetProductInfo(name)}");
                            AddSeparator();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        //продажа нескольких товаров
        private void SellMultiple_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Запрашиваем название товара
                string name = Interaction.InputBox("Введите наименование товара:", "Продажа нескольких товаров", "");
                if (string.IsNullOrWhiteSpace(name))
                    return;

                // Находим товар
                Product product = shop.FindByName(name);
                if (product == null)
                {
                    MessageBox.Show($"Товар \"{name}\" не найден!", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Получаем доступное количество
                string productInfo = shop.GetProductInfo(name);
                int available = 0;

                // Извлекаем количество из строки
                if (productInfo.Contains("Количество:"))
                {
                    string[] parts = productInfo.Split(';');
                    foreach (string part in parts)
                    {
                        if (part.Contains("Количество:"))
                        {
                            string countPart = part.Replace("Количество:", "").Trim();
                            int.TryParse(countPart, out available);
                            break;
                        }
                    }
                }

                // Запрашиваем количество для продажи
                string countStr = Interaction.InputBox(
                    $"Товар: {name}\nЦена за шт.: {product.Price:F2} руб.\nДоступно: {available} шт.\n\nВведите количество:",
                    "Продажа нескольких товаров", "1");

                if (!int.TryParse(countStr, out int count) || count <= 0)
                {
                    MessageBox.Show("Количество должно быть положительным числом!", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Считаем общую стоимость
                decimal totalCost = product.Price * count;

                // Подтверждение продажи
                var result = MessageBox.Show(
                    $"Продать {count} шт. товара \"{name}\"\n" +
                    $"Цена за шт.: {product.Price:F2} руб.\n" +
                    $"Общая стоимость: {totalCost:F2} руб.\n\nПродолжить?",
                    "Подтверждение продажи",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    shop.SellMultiple(name, count);
                    AppendToOutput($" Продано {count} шт. товара \"{name}\"");
                    AppendToOutput($"   Выручка: {totalCost:F2} руб.");
                    AppendToOutput($"   Остаток: {shop.GetProductInfo(name)}");
                    AddSeparator();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //отображение прибыли магазина
        private void ShowProfit_Click(object sender, RoutedEventArgs e)
        {
            AddSeparator();
            AppendToOutput(shop.GetProfitInfo());
            AddSeparator();
        }

        //отображение инвентаризации склада
        private void ShowInventory_Click(object sender, RoutedEventArgs e)
        {
            AddSeparator();
            AppendToOutput(shop.GetInventoryValue());
            AppendToOutput($"Всего наименований товаров: {shop.ProductCount}");
            AddSeparator();
        }

        //очистка окна вывода
        private void ClearOutput_Click(object sender, RoutedEventArgs e)
        {
            OutputTextBlock.Text = "";
        }
    }
}