using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AbazovObuvApp
{
    public partial class OrdersPage : Page
    {
        private bool isAdmin;

        public OrdersPage()
        {
            InitializeComponent();
            isAdmin = Core.CurrentUser != null &&
                      Core.CurrentUser.Roles != null &&
                      Core.CurrentUser.Roles.RoleName.Trim() == "Администратор";

            if (isAdmin)
            {
                AdminActionsPanel.Visibility = Visibility.Visible;
            }

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                List<Orders> orders = Core.Context.Orders
                    .Include(o => o.OrderItems.Select(oi => oi.Products))
                    .Include(o => o.OrderStatuses)
                    .Include(o => o.PickupPoints)
                    .OrderByDescending(o => o.OrderID)
                    .ToList();

                List<OrderDisplayItem> displayItems = orders.Select(o => OrderDisplayItem.FromEntity(o)).ToList();
                OrdersListView.ItemsSource = displayItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список заказов: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdmin)
            {
                return;
            }

            OrderEditWindow editWindow = new OrderEditWindow();
            editWindow.Owner = Application.Current.MainWindow;
            if (editWindow.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void OrdersListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!isAdmin || e.ChangedButton != MouseButton.Left)
            {
                return;
            }

            OrderDisplayItem selected = OrdersListView.SelectedItem as OrderDisplayItem;
            if (selected == null)
            {
                return;
            }

            OrderEditWindow editWindow = new OrderEditWindow(selected.OrderId);
            editWindow.Owner = Application.Current.MainWindow;
            if (editWindow.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdmin)
            {
                return;
            }

            OrderDisplayItem selected = OrdersListView.SelectedItem as OrderDisplayItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите заказ в списке, затем повторно нажмите «Удалить заказ».", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                "Удалить заказ №" + selected.OrderId + "?\nВсе позиции заказа также будут удалены.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                Orders entity = Core.Context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefault(o => o.OrderID == selected.OrderId);

                if (entity != null)
                {
                    Core.Context.OrderItems.RemoveRange(entity.OrderItems.ToList());
                    Core.Context.Orders.Remove(entity);
                    Core.Context.SaveChanges();
                    LoadOrders();
                    MessageBox.Show("Заказ успешно удалён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении заказа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (Core.MainFrame.CanGoBack)
            {
                Core.MainFrame.GoBack();
            }
        }
    }
}
