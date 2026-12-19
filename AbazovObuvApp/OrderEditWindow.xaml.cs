using ObuvApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace AbazovObuvApp
{
    public partial class OrderEditWindow : Window
    {
        private Orders currentOrder;
        private bool isEditMode;

        public OrderEditWindow(int? orderId = null)
        {
            InitializeComponent();
            LoadReferenceLists();

            if (orderId.HasValue)
            {
                isEditMode = true;
                currentOrder = Core.Context.Orders.FirstOrDefault(o => o.OrderID == orderId.Value);
                if (currentOrder != null)
                {
                    Title = "Редактирование заказа";
                    WindowHeaderTextBlock.Text = "Редактирование заказа №" + currentOrder.OrderID;
                    FillFormFromEntity();
                }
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
            StatusComboBox.ItemsSource = Core.Context.OrderStatuses.OrderBy(s => s.StatusName).ToList();
            PickupPointComboBox.ItemsSource = Core.Context.PickupPoints.OrderBy(p => p.Address).ToList();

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
            List<string> parts = new List<string>();
            if (currentOrder.OrderItems != null)
            {
                foreach (OrderItems oi in currentOrder.OrderItems)
                {
                    string article = oi.Products != null ? oi.Products.Article : string.Empty;
                    if (!string.IsNullOrEmpty(article))
                    {
                        parts.Add(article + ", " + oi.Quantity);
                    }
                }
            }

            OrderArticleTextBox.Text = string.Join(", ", parts);
            StatusComboBox.SelectedValue = currentOrder.StatusID;
            PickupPointComboBox.SelectedValue = currentOrder.PickupPointID;
            OrderDatePicker.SelectedDate = currentOrder.OrderDate;
            DeliveryDatePicker.SelectedDate = currentOrder.DeliveryDate;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string rawArticles = OrderArticleTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(rawArticles))
            {
                MessageBox.Show("Укажите артикул и количество товара (например: А112Т4, 2).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!OrderDatePicker.SelectedDate.HasValue || !DeliveryDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату заказа и дату выдачи.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string[] tokens = rawArticles.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .ToArray();

            if (tokens.Length < 2 || tokens.Length % 2 != 0)
            {
                MessageBox.Show("Неверный формат артикула заказа. Вводите парами через запятую: Артикул, Количество.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            List<OrderItems> parsedItems = new List<OrderItems>();
            for (int i = 0; i < tokens.Length; i += 2)
            {
                string article = tokens[i];
                int qty;
                if (!int.TryParse(tokens[i + 1], out qty) || qty <= 0)
                {
                    MessageBox.Show("Количество для артикула «" + article + "» должно быть положительным целым числом.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Products product = Core.Context.Products.FirstOrDefault(p => p.Article == article);
                if (product == null)
                {
                    MessageBox.Show("Товар с артикулом «" + article + "» не найден в базе данных.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                OrderItems newItem = new OrderItems();
                newItem.ProductID = product.ProductID;
                newItem.Quantity = qty;
                parsedItems.Add(newItem);
            }

            try
            {
                currentOrder.StatusID = (int)StatusComboBox.SelectedValue;
                currentOrder.PickupPointID = (int)PickupPointComboBox.SelectedValue;
                currentOrder.OrderDate = OrderDatePicker.SelectedDate.Value;
                currentOrder.DeliveryDate = DeliveryDatePicker.SelectedDate.Value;

                if (!isEditMode)
                {
                    currentOrder.UserID = Core.CurrentUser != null ? Core.CurrentUser.UserID : 1;
                    currentOrder.PickupCode = new Random().Next(100, 999);
                    Core.Context.Orders.Add(currentOrder);
                    Core.Context.SaveChanges();
                }
                else
                {
                    List<OrderItems> oldItems = Core.Context.OrderItems.Where(oi => oi.OrderID == currentOrder.OrderID).ToList();
                    Core.Context.OrderItems.RemoveRange(oldItems);
                }

                foreach (OrderItems item in parsedItems)
                {
                    item.OrderID = currentOrder.OrderID;
                    Core.Context.OrderItems.Add(item);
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
