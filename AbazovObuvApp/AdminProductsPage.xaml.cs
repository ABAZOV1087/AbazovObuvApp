using ObuvApp;
using System;
using System.Collections.Generic;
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
                MessageBox.Show("Не удалось загрузить список поставщиков: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                List<Products> products = Core.Context.Products.ToList();
                allProducts = products.Select(p => ProductDisplayItem.FromEntity(p)).ToList();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список товаров: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterControl_Changed(object sender, RoutedEventArgs e)
        {
            if (ProductsListView == null || allProducts == null)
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
                filtered = filtered.Where(item => item.SupplierText == "Поставщик: " + selectedSupplier);
            }

            string searchQuery = SearchTextBox.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchQuery))
            {
                filtered = filtered.Where(item =>
                    (item.Article ?? string.Empty).ToLower().Contains(searchQuery) ||
                    (item.CategoryAndName ?? string.Empty).ToLower().Contains(searchQuery) ||
                    (item.DescriptionText ?? string.Empty).ToLower().Contains(searchQuery) ||
                    (item.ManufacturerText ?? string.Empty).ToLower().Contains(searchQuery) ||
                    (item.SupplierText ?? string.Empty).ToLower().Contains(searchQuery) ||
                    (item.UnitText ?? string.Empty).ToLower().Contains(searchQuery));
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
                MessageBox.Show("Выберите товар в списке для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isUsedInOrder = Core.Context.OrderItems.Any(oi => oi.ProductID == selected.ProductId);
            if (isUsedInOrder)
            {
                MessageBox.Show("Невозможно удалить товар, так как он присутствует в одном или нескольких заказах.", "Запрещено", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                "Вы уверены, что хотите удалить товар «" + selected.CategoryAndName + "» (артикул " + selected.Article + ")?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                Products entity = Core.Context.Products.FirstOrDefault(p => p.ProductID == selected.ProductId);
                if (entity != null)
                {
                    Core.Context.Products.Remove(entity);
                    Core.Context.SaveChanges();
                    LoadProducts();
                    MessageBox.Show("Товар успешно удалён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении товара: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OrdersManageButton_Click(object sender, RoutedEventArgs e)
        {
            Core.MainFrame.Navigate(new OrdersPage());
        }

    }
}
