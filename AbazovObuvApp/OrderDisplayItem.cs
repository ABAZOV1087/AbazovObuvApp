using System;
using System.Collections.Generic;
using System.Linq;

namespace AbazovObuvApp
{
    public class OrderDisplayItem
    {
        public int OrderId { get; set; }

        public string OrderArticleText { get; set; }

        public string StatusText { get; set; }

        public string PickupAddressText { get; set; }

        public string OrderDateText { get; set; }

        public string DeliveryDateText { get; set; }

        public static OrderDisplayItem FromEntity(Orders order)
        {
            OrderDisplayItem item = new OrderDisplayItem();
            item.OrderId = order.OrderID;

            List<string> articleParts = new List<string>();
            if (order.OrderItems != null)
            {
                foreach (OrderItems orderItem in order.OrderItems)
                {
                    string article = orderItem.Products != null ? orderItem.Products.Article : ("ID:" + orderItem.ProductID);
                    articleParts.Add(article + ", " + orderItem.Quantity);
                }
            }

            item.OrderArticleText = articleParts.Count > 0
                ? string.Join(", ", articleParts)
                : "Нет позиций";

            string statusName = order.OrderStatuses != null ? order.OrderStatuses.StatusName : string.Empty;
            item.StatusText = "Статус заказа: " + statusName;

            string address = order.PickupPoints != null ? order.PickupPoints.Address : string.Empty;
            item.PickupAddressText = "Адрес пункта выдачи: " + address;

            item.OrderDateText = "Дата заказа: " + order.OrderDate.ToString("dd.MM.yyyy");
            item.DeliveryDateText = order.DeliveryDate.ToString("dd.MM.yyyy");

            return item;
        }
    }
}
