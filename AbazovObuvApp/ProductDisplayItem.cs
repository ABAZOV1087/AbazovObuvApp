using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace AbazovObuvApp
{
    public class ProductDisplayItem
    {
        public int ProductId { get; set; }

        public string Article { get; set; }

        public string CategoryAndName { get; set; }

        public string DescriptionText { get; set; }

        public string ManufacturerText { get; set; }

        public string SupplierText { get; set; }

        public decimal BasePrice { get; set; }

        public decimal FinalPrice { get; set; }

        public bool HasDiscount { get; set; }

        public string BasePriceFormatted { get; set; }

        public string FinalPriceFormatted { get; set; }

        public Visibility BasePriceVisibility { get; set; }

        public string UnitText { get; set; }

        public int TotalQuantity { get; set; }

        public string StockText { get; set; }

        public int DiscountPercent { get; set; }

        public string DiscountText { get; set; }

        public string ImagePath { get; set; }

        public Brush RowBackground { get; set; }

        public static ProductDisplayItem FromEntity(Products product)
        {
            ProductDisplayItem item = new ProductDisplayItem();
            item.ProductId = product.ProductID;
            item.Article = product.Article;

            string categoryName = product.Categories != null ? product.Categories.CategoryName : string.Empty;
            item.CategoryAndName = categoryName + " | " + product.ProductName;

            string description = string.IsNullOrWhiteSpace(product.Description) ? "Описание отсутствует" : product.Description;
            item.DescriptionText = "Описание товара: " + description;

            string manufacturer = product.Manufacturers != null ? product.Manufacturers.ManufacturerName : string.Empty;
            item.ManufacturerText = "Производитель: " + manufacturer;

            string supplier = product.Suppliers != null ? product.Suppliers.SupplierName : string.Empty;
            item.SupplierText = "Поставщик: " + supplier;

            item.BasePrice = product.Price;
            item.DiscountPercent = product.Discount;
            item.HasDiscount = product.Discount > 0;

            if (item.HasDiscount)
            {
                decimal discountFactor = 1m - (product.Discount / 100m);
                item.FinalPrice = Math.Round(product.Price * discountFactor, 2);
                item.BasePriceFormatted = product.Price.ToString("N2") + " руб.";
                item.FinalPriceFormatted = item.FinalPrice.ToString("N2") + " руб.";
                item.BasePriceVisibility = Visibility.Visible;
            }
            else
            {
                item.FinalPrice = product.Price;
                item.BasePriceFormatted = string.Empty;
                item.FinalPriceFormatted = product.Price.ToString("N2") + " руб.";
                item.BasePriceVisibility = Visibility.Collapsed;
            }

            string unitName = product.Units != null ? product.Units.UnitName : "шт.";
            item.UnitText = "Единица измерения: " + unitName;

            int stockSum = 0;
            if (product.ProductStock != null)
            {
                stockSum = product.ProductStock.Sum(s => s.Quantity);
            }

            item.TotalQuantity = stockSum;
            item.StockText = "Количество на складе: " + stockSum.ToString();
            item.DiscountText = product.Discount.ToString() + "%";

            item.ImagePath = ResolvePhotoPath(product.Photo);
            item.RowBackground = ResolveRowBackground(stockSum, product.Discount);

            return item;
        }

        private static string ResolvePhotoPath(string photoFileName)
        {
            if (!string.IsNullOrWhiteSpace(photoFileName))
            {
                string trimmedName = photoFileName.Trim();
                string diskPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", trimmedName);
                if (File.Exists(diskPath))
                {
                    return diskPath;
                }
                return "/Resources/" + trimmedName;
            }

            string placeholderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "picture.png");
            if (File.Exists(placeholderPath))
            {
                return placeholderPath;
            }

            return "/Resources/picture.png";
        }

        private static Brush ResolveRowBackground(int totalQuantity, int discountPercent)
        {
            BrushConverter converter = new BrushConverter();
            if (totalQuantity <= 0)
            {
                return (Brush)converter.ConvertFromString("#ADD8E6");
            }
            if (discountPercent > 15)
            {
                return (Brush)converter.ConvertFromString("#2E8B57");
            }
            return (Brush)converter.ConvertFromString("#FFFFFF");
        }
    }
}
