using ObuvApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AbazovObuvApp
{
    public partial class ClientProductsPage : Page
    {
        public ClientProductsPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                List<Products> products = Core.Context.Products.ToList();
                List<ProductDisplayItem> items = products.Select(p => ProductDisplayItem.FromEntity(p)).ToList();
                ProductsListView.ItemsSource = items;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
