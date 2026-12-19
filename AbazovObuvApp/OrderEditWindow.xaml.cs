using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace AbazovObuvApp
{
    public class ProductChoiceItem
    {
        public int ProductId { get; set; }

        public string Article { get; set; }

        public string ProductName { get; set; }

        public string DisplayText { get; set; }
    }

    public class OrderItemRow
    {
        public int ProductId { get; set; }

        public string Article { get; set; }

        public string ProductName { get; set; }

        public int Quantity { get; set; }
    }

    public partial class OrderEditWindow : Window
    {
        private Orders currentOrder;
        private bool isEditMode;
        private ObservableCollection<OrderItemRow> orderItemRows = new ObservableCollection<OrderItemRow>();

        public OrderEditWindow(int? orderId = null)
        {
            InitializeComponent();
            OrderItemsListView.ItemsSource = orderItemRows;
            LoadReferenceLists();

            if (orderId.HasValue)
            {
                isEditMode = true;
                currentOrder = Core.Context.Orders
                    .Include(o => o.OrderItems.Select(oi => oi.Products))
                    .FirstOrDefault(o => o.OrderID == orderId.Value);

                if (currentOrder == null)
                {
                    MessageBox.Show("Выбранный заказ не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Loaded += (s, e) => Close();
                    return;
                }

                Title = "Редактирование заказа";
                WindowHeaderTextBlock.Text = "Редактирование заказа №" + currentOrder.OrderID;
                FillFormFromEntity();
            }
            else
            {
                isEditMode = false;
                currentOrder = new Orders();
                Title = "Добавление заказа";
                WindowHeaderTextBlock.Text = "Добавление нового заказа";
                OrderDatePicker.SelectedDate = DateTime.Today;
                DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(3);
            }
        }

        private void LoadReferenceLists()
        {
            List<ProductChoiceItem> productChoices = Core.Context.Products
                .OrderBy(p => p.Article)
                .Select(p => new ProductChoiceItem
                {
                    ProductId = p.ProductID,
                    Article = p.Article,
                    ProductName = p.ProductName,
                    DisplayText = p.Article + " — " + p.ProductName
                })
                .ToList();

            ProductComboBox.ItemsSource = productChoices;
            StatusComboBox.ItemsSource = Core.Context.OrderStatuses.OrderBy(s => s.StatusName).ToList();
            PickupPointComboBox.ItemsSource = Core.Context.PickupPoints.OrderBy(p => p.Address).ToList();

            if (ProductComboBox.Items.Count > 0)
            {
                ProductComboBox.SelectedIndex = 0;
            }
            if (StatusComboBox.Items.Count > 0)
            {
                StatusComboBox.SelectedIndex = 0;
            }
            if (PickupPointComboBox.Items.Count > 0)
            {
                PickupPointComboBox.SelectedIndex = 0;
            }
        }

        private void FillFormFromEntity()
        {
            orderItemRows.Clear();
            if (currentOrder.OrderItems != null)
            {
                foreach (OrderItems oi in currentOrder.OrderItems)
                {
                    OrderItemRow row = new OrderItemRow();
                    row.ProductId = oi.ProductID;
                    row.Article = oi.Products != null ? oi.Products.Article : ("ID:" + oi.ProductID);
                    row.ProductName = oi.Products != null ? oi.Products.ProductName : string.Empty;
                    row.Quantity = oi.Quantity;
                    orderItemRows.Add(row);
                }
            }

            StatusComboBox.SelectedValue = currentOrder.StatusID;
            PickupPointComboBox.SelectedValue = currentOrder.PickupPointID;
            OrderDatePicker.SelectedDate = currentOrder.OrderDate;
            DeliveryDatePicker.SelectedDate = currentOrder.DeliveryDate;
        }

        private void AddItemButton_Click(object sender, RoutedEventArgs e)
        {
            ProductChoiceItem selectedProduct = ProductComboBox.SelectedItem as ProductChoiceItem;
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар из выпадающего списка.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int qty;
            if (!int.TryParse(ItemQuantityTextBox.Text.Trim(), out qty) || qty <= 0)
            {
                MessageBox.Show("Количество должно быть положительным целым числом.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderItemRow existing = orderItemRows.FirstOrDefault(r => r.ProductId == selectedProduct.ProductId);
            if (existing != null)
            {
                existing.Quantity += qty;
                OrderItemsListView.Items.Refresh();
            }
            else
            {
                OrderItemRow newRow = new OrderItemRow();
                newRow.ProductId = selectedProduct.ProductId;
                newRow.Article = selectedProduct.Article;
                newRow.ProductName = selectedProduct.ProductName;
                newRow.Quantity = qty;
                orderItemRows.Add(newRow);
            }

            ItemQuantityTextBox.Text = "1";
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            OrderItemRow selected = OrderItemsListView.SelectedItem as OrderItemRow;
            if (selected == null)
            {
                MessageBox.Show("Выберите строку в таблице позиций заказа.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            orderItemRows.Remove(selected);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (orderItemRows.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну позицию товара в заказ.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (StatusComboBox.SelectedValue == null || PickupPointComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус заказа и адрес пункта выдачи.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!OrderDatePicker.SelectedDate.HasValue || !DeliveryDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату заказа и дату выдачи.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime orderDate = OrderDatePicker.SelectedDate.Value.Date;
            DateTime deliveryDate = DeliveryDatePicker.SelectedDate.Value.Date;
            if (deliveryDate < orderDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                currentOrder.StatusID = (int)StatusComboBox.SelectedValue;
                currentOrder.PickupPointID = (int)PickupPointComboBox.SelectedValue;
                currentOrder.OrderDate = orderDate;
                currentOrder.DeliveryDate = deliveryDate;

                if (!isEditMode)
                {
                    int fallbackUserId = Core.Context.Users.Select(u => u.UserID).FirstOrDefault();
                    currentOrder.UserID = Core.CurrentUser != null ? Core.CurrentUser.UserID : fallbackUserId;
                    currentOrder.PickupCode = new Random().Next(100, 1000);
                    Core.Context.Orders.Add(currentOrder);
                    Core.Context.SaveChanges();
                }
                else
                {
                    List<OrderItems> oldItems = Core.Context.OrderItems
                        .Where(oi => oi.OrderID == currentOrder.OrderID)
                        .ToList();
                    Core.Context.OrderItems.RemoveRange(oldItems);
                }

                foreach (OrderItemRow row in orderItemRows)
                {
                    OrderItems newItem = new OrderItems();
                    newItem.OrderID = currentOrder.OrderID;
                    newItem.ProductID = row.ProductId;
                    newItem.Quantity = row.Quantity;
                    Core.Context.OrderItems.Add(newItem);
                }

                Core.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения заказа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
