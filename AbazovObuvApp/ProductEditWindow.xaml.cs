using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AbazovObuvApp
{
    public partial class ProductEditWindow : Window
    {
        private Products currentProduct;
        private bool isEditMode;
        private string selectedSourceImagePath;
        private string originalPhotoFileName;

        public ProductEditWindow(int? productId = null)
        {
            InitializeComponent();
            LoadReferenceLists();

            if (productId.HasValue)
            {
                isEditMode = true;
                currentProduct = Core.Context.Products
                    .Include(p => p.ProductStock)
                    .FirstOrDefault(p => p.ProductID == productId.Value);

                if (currentProduct == null)
                {
                    MessageBox.Show("Выбранный товар не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Loaded += (s, e) => Close();
                    return;
                }

                Title = "Редактирование товара";
                WindowHeaderTextBlock.Text = "Редактирование товара";
                FillFormFromEntity();
            }
            else
            {
                isEditMode = false;
                currentProduct = new Products();
                Title = "Добавление товара";
                WindowHeaderTextBlock.Text = "Добавление нового товара";
                ProductIdPanel.Visibility = Visibility.Collapsed;
                DiscountTextBox.Text = "0";
                QuantityTextBox.Text = "0";
                SetPreviewImage(GetPlaceholderPath());
            }
        }

        private void LoadReferenceLists()
        {
            CategoryComboBox.ItemsSource = Core.Context.Categories.OrderBy(c => c.CategoryName).ToList();
            ManufacturerComboBox.ItemsSource = Core.Context.Manufacturers.OrderBy(m => m.ManufacturerName).ToList();
            SupplierComboBox.ItemsSource = Core.Context.Suppliers.OrderBy(s => s.SupplierName).ToList();
            UnitComboBox.ItemsSource = Core.Context.Units.OrderBy(u => u.UnitName).ToList();
            SizeRangeComboBox.ItemsSource = Core.Context.SizeRanges.OrderBy(sr => sr.RangeValue).ToList();

            if (CategoryComboBox.Items.Count > 0)
            {
                CategoryComboBox.SelectedIndex = 0;
            }
            if (ManufacturerComboBox.Items.Count > 0)
            {
                ManufacturerComboBox.SelectedIndex = 0;
            }
            if (SupplierComboBox.Items.Count > 0)
            {
                SupplierComboBox.SelectedIndex = 0;
            }
            if (UnitComboBox.Items.Count > 0)
            {
                UnitComboBox.SelectedIndex = 0;
            }
            if (SizeRangeComboBox.Items.Count > 0)
            {
                SizeRangeComboBox.SelectedIndex = 0;
            }
        }

        private void FillFormFromEntity()
        {
            ProductIdPanel.Visibility = Visibility.Visible;
            ProductIdTextBox.Text = currentProduct.ProductID.ToString();
            ArticleTextBox.Text = currentProduct.Article;
            NameTextBox.Text = currentProduct.ProductName;
            CategoryComboBox.SelectedValue = currentProduct.CategoryID;
            ManufacturerComboBox.SelectedValue = currentProduct.ManufacturerID;
            SupplierComboBox.SelectedValue = currentProduct.SupplierID;
            UnitComboBox.SelectedValue = currentProduct.UnitID;
            SizeRangeComboBox.SelectedValue = currentProduct.SizeRangeID;
            PriceTextBox.Text = currentProduct.Price.ToString("0.00", CultureInfo.InvariantCulture);
            DiscountTextBox.Text = currentProduct.Discount.ToString();
            DescriptionTextBox.Text = currentProduct.Description ?? string.Empty;

            int totalStock = 0;
            if (currentProduct.ProductStock != null)
            {
                totalStock = currentProduct.ProductStock.Sum(s => s.Quantity);
            }
            QuantityTextBox.Text = totalStock.ToString();

            originalPhotoFileName = currentProduct.Photo;
            SetPreviewImage(ResolveCurrentPhotoPath(currentProduct.Photo));
        }

        private string GetResourcesFolder()
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            return folder;
        }

        private string GetPlaceholderPath()
        {
            string diskPath = Path.Combine(GetResourcesFolder(), "picture.png");
            if (File.Exists(diskPath))
            {
                return diskPath;
            }
            return "pack://application:,,,/Resources/picture.png";
        }

        private string ResolveCurrentPhotoPath(string photoName)
        {
            if (!string.IsNullOrWhiteSpace(photoName))
            {
                string trimmed = photoName.Trim();
                string diskPath = Path.Combine(GetResourcesFolder(), trimmed);
                if (File.Exists(diskPath))
                {
                    return diskPath;
                }
                return "pack://application:,,,/Resources/" + trimmed;
            }
            return GetPlaceholderPath();
        }

        private void SetPreviewImage(string path)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                if (path.StartsWith("pack://", StringComparison.OrdinalIgnoreCase))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(path, UriKind.Absolute);
                    bitmap.EndInit();
                }
                else
                {
                    byte[] bytes = File.ReadAllBytes(path);
                    using (MemoryStream stream = new MemoryStream(bytes))
                    {
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.StreamSource = stream;
                        bitmap.EndInit();
                    }
                }
                bitmap.Freeze();
                ProductImagePreview.Source = bitmap;
            }
            catch
            {
                ProductImagePreview.Source = null;
            }
        }

        private void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите изображение товара";
            dialog.Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (dialog.ShowDialog() == true)
            {
                selectedSourceImagePath = dialog.FileName;
                SetPreviewImage(selectedSourceImagePath);
            }
        }

        private string SaveResizedImage(string sourcePath, out string fullSavedPath)
        {
            byte[] bytes = File.ReadAllBytes(sourcePath);
            BitmapImage sourceBitmap = new BitmapImage();
            using (MemoryStream stream = new MemoryStream(bytes))
            {
                sourceBitmap.BeginInit();
                sourceBitmap.CacheOption = BitmapCacheOption.OnLoad;
                sourceBitmap.StreamSource = stream;
                sourceBitmap.EndInit();
                sourceBitmap.Freeze();
            }

            double scaleX = 300.0 / sourceBitmap.PixelWidth;
            double scaleY = 200.0 / sourceBitmap.PixelHeight;
            double scale = Math.Min(1.0, Math.Min(scaleX, scaleY));

            BitmapSource outputBitmap = sourceBitmap;
            if (scale < 1.0)
            {
                outputBitmap = new TransformedBitmap(sourceBitmap, new ScaleTransform(scale, scale));
            }

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(outputBitmap));

            string newFileName = "product_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
            fullSavedPath = Path.Combine(GetResourcesFolder(), newFileName);

            using (FileStream fileStream = new FileStream(fullSavedPath, FileMode.Create, FileAccess.Write))
            {
                encoder.Save(fileStream);
            }

            return newFileName;
        }

        private void TryDeleteOldPhoto(string oldPhotoName)
        {
            if (string.IsNullOrWhiteSpace(oldPhotoName))
            {
                return;
            }

            string trimmedName = oldPhotoName.Trim();
            if (string.Equals(trimmedName, "picture.png", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            bool isUsedElsewhere = Core.Context.Products.Any(p => p.ProductID != currentProduct.ProductID && p.Photo == trimmedName);
            if (isUsedElsewhere)
            {
                return;
            }

            string oldFilePath = Path.Combine(GetResourcesFolder(), trimmedName);
            if (!File.Exists(oldFilePath))
            {
                return;
            }

            try
            {
                File.Delete(oldFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Данные сохранены, но старое изображение не удалось удалить: " + ex.Message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string article = ArticleTextBox.Text.Trim();
            string productName = NameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(article) || string.IsNullOrWhiteSpace(productName))
            {
                MessageBox.Show("Заполните обязательные поля: «Артикул» и «Наименование товара».", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CategoryComboBox.SelectedValue == null ||
                ManufacturerComboBox.SelectedValue == null ||
                SupplierComboBox.SelectedValue == null ||
                UnitComboBox.SelectedValue == null ||
                SizeRangeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите значения во всех выпадающих списках (категория, производитель, поставщик, единица измерения, размерный ряд).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string normalizedPrice = PriceTextBox.Text.Trim().Replace(',', '.');
            decimal price;
            if (!decimal.TryParse(normalizedPrice, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price) || price < 0)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом (например: 3490.50).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int discount;
            if (!int.TryParse(DiscountTextBox.Text.Trim(), out discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int quantity;
            if (!int.TryParse(QuantityTextBox.Text.Trim(), out quantity) || quantity < 0)
            {
                MessageBox.Show("Количество на складе должно быть целым неотрицательным числом.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool duplicateArticle = Core.Context.Products.Any(p => p.Article == article && p.ProductID != currentProduct.ProductID);
            if (duplicateArticle)
            {
                MessageBox.Show("Товар с артикулом «" + article + "» уже существует. Укажите уникальный артикул.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string createdPhotoFullPath = null;
            bool photoReplaced = !string.IsNullOrEmpty(selectedSourceImagePath);

            try
            {
                currentProduct.Article = article;
                currentProduct.ProductName = productName;
                currentProduct.CategoryID = (int)CategoryComboBox.SelectedValue;
                currentProduct.ManufacturerID = (int)ManufacturerComboBox.SelectedValue;
                currentProduct.SupplierID = (int)SupplierComboBox.SelectedValue;
                currentProduct.UnitID = (int)UnitComboBox.SelectedValue;
                currentProduct.SizeRangeID = (int)SizeRangeComboBox.SelectedValue;
                currentProduct.Price = Math.Round(price, 2);
                currentProduct.Discount = discount;
                currentProduct.Description = DescriptionTextBox.Text.Trim();

                if (photoReplaced)
                {
                    currentProduct.Photo = SaveResizedImage(selectedSourceImagePath, out createdPhotoFullPath);
                }

                if (!isEditMode)
                {
                    Core.Context.Products.Add(currentProduct);
                    Core.Context.SaveChanges();

                    ProductStock newStock = new ProductStock();
                    newStock.ProductID = currentProduct.ProductID;
                    newStock.SizeValue = 40;
                    newStock.Quantity = quantity;
                    Core.Context.ProductStock.Add(newStock);
                }
                else
                {
                    List<ProductStock> stockRows = Core.Context.ProductStock
                        .Where(s => s.ProductID == currentProduct.ProductID)
                        .OrderBy(s => s.SizeValue)
                        .ToList();

                    if (stockRows.Count > 0)
                    {
                        stockRows[0].Quantity = quantity;
                        for (int i = 1; i < stockRows.Count; i++)
                        {
                            stockRows[i].Quantity = 0;
                        }
                    }
                    else
                    {
                        ProductStock newStock = new ProductStock();
                        newStock.ProductID = currentProduct.ProductID;
                        newStock.SizeValue = 40;
                        newStock.Quantity = quantity;
                        Core.Context.ProductStock.Add(newStock);
                    }
                }

                Core.Context.SaveChanges();

                if (isEditMode && photoReplaced)
                {
                    TryDeleteOldPhoto(originalPhotoFileName);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(createdPhotoFullPath) && File.Exists(createdPhotoFullPath))
                {
                    try
                    {
                        File.Delete(createdPhotoFullPath);
                    }
                    catch
                    {
                    }
                }

                MessageBox.Show("Ошибка сохранения товара: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
