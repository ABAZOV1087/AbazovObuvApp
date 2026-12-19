using ObuvApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AbazovObuvApp
{
    public partial class ManagerProductsPage : Page
    {
        private List<ProductDisplayItem> allProducts = new List<ProductDisplayItem>();

        public ManagerProductsPage()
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

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            Core.MainFrame.Navigate(new OrdersPage());
        }

    }
}
