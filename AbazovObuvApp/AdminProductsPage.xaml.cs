using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AbazovObuvApp
{
    public partial class AdminProductsPage : Page
    {
        private List<ProductDisplayItem> allProducts = new List<ProductDisplayItem>();

        public AdminProductsPage()
        {
            InitializeComponent();
            LoadSuppliers();
            LoadProducts();
        }

        private void LoadSuppliers()
        {
            try
            {
                List<string> suppliers = Core.Context.Suppliers
                    .Select(s => s.SupplierName)
                    .OrderBy(name => name)
                    .ToList();

                suppliers.Insert(0, "Все поставщики");
                SupplierFilterComboBox.ItemsSource = suppliers;
                SupplierFilterComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список поставщиков: " + ex.Message + "\nПроверьте подключение к базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                List<Products> products = Core.Context.Products
                    .Include(p => p.Categories)
                    .Include(p => p.Manufacturers)
                    .Include(p => p.Suppliers)
                    .Include(p => p.Units)
                    .Include(p => p.ProductStock)
                    .ToList();

                allProducts = products.Select(p => ProductDisplayItem.FromEntity(p)).ToList();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список товаров: " + ex.Message + "\nПроверьте подключение к базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterControl_Changed(object sender, RoutedEventArgs e)
        {
            if (ProductsListView == null || SupplierFilterComboBox == null || SortComboBox == null || SearchTextBox == null || allProducts == null)
            {
                return;
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<ProductDisplayItem> filtered = allProducts;

            string selectedSupplier = SupplierFilterComboBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedSupplier) && selectedSupplier != "Все поставщики")
            {
                filtered = filtered.Where(item => item.SupplierName == selectedSupplier);
            }

            string searchQuery = SearchTextBox.Text.Trim().ToLowerInvariant();
            if (!string.IsNullOrEmpty(searchQuery))
            {
                string[] searchTerms = searchQuery.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                filtered = filtered.Where(item => searchTerms.All(term => item.SearchIndex.Contains(term)));
            }

            int sortIndex = SortComboBox.SelectedIndex;
            if (sortIndex == 1)
            {
                filtered = filtered.OrderBy(item => item.TotalQuantity);
            }
            else if (sortIndex == 2)
            {
                filtered = filtered.OrderByDescending(item => item.TotalQuantity);
            }

            ProductsListView.ItemsSource = filtered.ToList();
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            ProductEditWindow editWindow = new ProductEditWindow();
            editWindow.Owner = Application.Current.MainWindow;
            if (editWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void ProductsListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left)
            {
                return;
            }

            ProductDisplayItem selected = ProductsListView.SelectedItem as ProductDisplayItem;
            if (selected == null)
            {
                return;
            }

            ProductEditWindow editWindow = new ProductEditWindow(selected.ProductId);
            editWindow.Owner = Application.Current.MainWindow;
            if (editWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            ProductDisplayItem selected = ProductsListView.SelectedItem as ProductDisplayItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар в списке, затем повторно нажмите «Удалить товар».", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isUsedInOrder = Core.Context.OrderItems.Any(oi => oi.ProductID == selected.ProductId);
            if (isUsedInOrder)
            {
                MessageBox.Show("Товар «" + selected.CategoryAndName + "» нельзя удалить, так как он присутствует в заказах.\nСначала удалите товар из соответствующих заказов.", "Удаление запрещено", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                "Удалить товар «" + selected.CategoryAndName + "» (артикул " + selected.Article + ")?\nОперация необратима.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                Products entity = Core.Context.Products
                    .Include(p => p.ProductStock)
                    .FirstOrDefault(p => p.ProductID == selected.ProductId);

                if (entity == null)
                {
                    MessageBox.Show("Товар не найден в базе данных. Список будет обновлён.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadProducts();
                    return;
                }

                string photoToDelete = entity.Photo;
                Core.Context.ProductStock.RemoveRange(entity.ProductStock.ToList());
                Core.Context.Products.Remove(entity);
                Core.Context.SaveChanges();

                TryDeleteUnusedPhoto(photoToDelete);
                LoadProducts();
                MessageBox.Show("Товар успешно удалён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении товара: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TryDeleteUnusedPhoto(string photoFileName)
        {
            if (string.IsNullOrWhiteSpace(photoFileName))
            {
                return;
            }

            string trimmedName = photoFileName.Trim();
            if (string.Equals(trimmedName, "picture.png", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            bool isUsedElsewhere = Core.Context.Products.Any(p => p.Photo == trimmedName);
            if (isUsedElsewhere)
            {
                return;
            }

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", trimmedName);
            if (!File.Exists(filePath))
            {
                return;
            }

            try
            {
                File.Delete(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Товар удалён, но файл изображения не удалось удалить: " + ex.Message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OrdersManageButton_Click(object sender, RoutedEventArgs e)
        {
            Core.MainFrame.Navigate(new OrdersPage());
        }
    }
}
