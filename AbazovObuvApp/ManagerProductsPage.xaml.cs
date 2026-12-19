using System;
using System.Collections.Generic;
using System.Data.Entity;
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

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            Core.MainFrame.Navigate(new OrdersPage());
        }
    }
}
