using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AbazovObuvApp
{
    public class ProductDisplayItem
    {
        public int ProductId { get; set; }

        public string Article { get; set; }

        public string CategoryAndName { get; set; }

        public string DescriptionText { get; set; }

        public string ManufacturerText { get; set; }

        public string SupplierName { get; set; }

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

        public string PhotoFileName { get; set; }

        public ImageSource ProductImage { get; set; }

        public string SearchIndex { get; set; }

        public Brush RowBackground { get; set; }

        public static ProductDisplayItem FromEntity(Products product)
        {
            ProductDisplayItem item = new ProductDisplayItem();
            item.ProductId = product.ProductID;
            item.Article = product.Article ?? string.Empty;

            string categoryName = product.Categories != null ? product.Categories.CategoryName : string.Empty;
            string productName = product.ProductName ?? string.Empty;
            item.CategoryAndName = categoryName + " | " + productName;

            string rawDescription = product.Description ?? string.Empty;
            string description = string.IsNullOrWhiteSpace(rawDescription) ? "Описание отсутствует" : rawDescription;
            item.DescriptionText = "Описание товара: " + description;

            string manufacturer = product.Manufacturers != null ? product.Manufacturers.ManufacturerName : string.Empty;
            item.ManufacturerText = "Производитель: " + manufacturer;

            string supplier = product.Suppliers != null ? product.Suppliers.SupplierName : string.Empty;
            item.SupplierName = supplier;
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

            item.PhotoFileName = product.Photo;
            item.ProductImage = LoadImageWithoutLock(product.Photo);
            item.RowBackground = ResolveRowBackground(stockSum, product.Discount);

            string[] searchParts = new string[]
            {
                item.Article,
                categoryName,
                productName,
                rawDescription,
                manufacturer,
                supplier,
                unitName
            };
            item.SearchIndex = string.Join(" ", searchParts).ToLowerInvariant();

            return item;
        }

        private static ImageSource LoadImageWithoutLock(string photoFileName)
        {
            string resourcesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");

            if (!string.IsNullOrWhiteSpace(photoFileName))
            {
                string trimmedName = photoFileName.Trim();
                string diskPath = Path.Combine(resourcesDir, trimmedName);
                ImageSource diskImage = TryLoadFromDisk(diskPath);
                if (diskImage != null)
                {
                    return diskImage;
                }

                ImageSource packImage = TryLoadFromPack("pack://application:,,,/Resources/" + trimmedName);
                if (packImage != null)
                {
                    return packImage;
                }
            }

            string placeholderDiskPath = Path.Combine(resourcesDir, "picture.png");
            ImageSource placeholderDisk = TryLoadFromDisk(placeholderDiskPath);
            if (placeholderDisk != null)
            {
                return placeholderDisk;
            }

            return TryLoadFromPack("pack://application:,,,/Resources/picture.png");
        }

        private static ImageSource TryLoadFromDisk(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                using (MemoryStream stream = new MemoryStream(bytes))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    return bitmap;
                }
            }
            catch
            {
                return null;
            }
        }

        private static ImageSource TryLoadFromPack(string packUri)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(packUri, UriKind.Absolute);
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch
            {
                return null;
            }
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
