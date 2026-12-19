using Microsoft.Win32;
using ObuvApp;
using System;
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
                currentProduct = Core.Context.Products.FirstOrDefault(p => p.ProductID == productId.Value);
                if (currentProduct != null)
                {
                    Title = "Редактирование товара";
                    WindowHeaderTextBlock.Text = "Редактирование товара";
                    FillFormFromEntity();
                }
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
                SetPreviewImage(GetResourcesPlaceholderPath());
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
            PriceTextBox.Text = currentProduct.Price.ToString("0.00");
            DiscountTextBox.Text = currentProduct.Discount.ToString();
            DescriptionTextBox.Text = currentProduct.Description ?? string.Empty;

            int totalStock = 0;
            if (currentProduct.ProductStock != null)
            {
                totalStock = currentProduct.ProductStock.Sum(s => s.Quantity);
            }
            QuantityTextBox.Text = totalStock.ToString();

            originalPhotoFileName = currentProduct.Photo;
            string previewPath = ResolveCurrentPhotoPath(currentProduct.Photo);
            SetPreviewImage(previewPath);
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

        private string GetResourcesPlaceholderPath()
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
            return GetResourcesPlaceholderPath();
        }

        private void SetPreviewImage(string path)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(path, UriKind.RelativeOrAbsolute);
                bitmap.EndInit();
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

        private string SaveResizedImageToAppFolder(string sourcePath)
        {
            BitmapImage sourceBitmap = new BitmapImage();
            sourceBitmap.BeginInit();
            sourceBitmap.CacheOption = BitmapCacheOption.OnLoad;
            sourceBitmap.UriSource = new Uri(sourcePath, UriKind.Absolute);
            sourceBitmap.EndInit();

            double scaleX = 300.0 / sourceBitmap.PixelWidth;
            double scaleY = 200.0 / sourceBitmap.PixelHeight;
            double scale = Math.Min(scaleX, scaleY);

            TransformedBitmap resized = new TransformedBitmap(sourceBitmap, new ScaleTransform(scale, scale));
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(resized));

            string newFileName = "product_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
            string destinationPath = Path.Combine(GetResourcesFolder(), newFileName);

            using (FileStream stream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write))
            {
                encoder.Save(stream);
            }

            if (isEditMode && !string.IsNullOrWhiteSpace(originalPhotoFileName) && originalPhotoFileName != "picture.png")
            {
                string oldFilePath = Path.Combine(GetResourcesFolder(), originalPhotoFileName.Trim());
                if (File.Exists(oldFilePath))
                {
                    try
                    {
                        File.Delete(oldFilePath);
                    }
                    catch
                    {
                    }
                }
            }

            return newFileName;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string article = ArticleTextBox.Text.Trim();
            string productName = NameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(article) || string.IsNullOrWhiteSpace(productName))
            {
                MessageBox.Show("Заполните обязательные поля: Артикул и Наименование товара.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal price;
            if (!decimal.TryParse(PriceTextBox.Text.Replace('.', ','), out price) || price < 0)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом (допускаются копейки).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                MessageBox.Show("Товар с таким артикулом уже существует в базе данных.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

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

                if (!string.IsNullOrEmpty(selectedSourceImagePath))
                {
                    currentProduct.Photo = SaveResizedImageToAppFolder(selectedSourceImagePath);
                }

                if (!isEditMode)
                {
                    Core.Context.Products.Add(currentProduct);
                    Core.Context.SaveChanges();

                    ProductStock stock = new ProductStock();
                    stock.ProductID = currentProduct.ProductID;
                    stock.SizeValue = 40;
                    stock.Quantity = quantity;
                    Core.Context.ProductStock.Add(stock);
                }
                else
                {
                    ProductStock firstStock = Core.Context.ProductStock.FirstOrDefault(s => s.ProductID == currentProduct.ProductID);
                    if (firstStock != null)
                    {
                        firstStock.Quantity = quantity;
                    }
                    else
                    {
                        ProductStock stock = new ProductStock();
                        stock.ProductID = currentProduct.ProductID;
                        stock.SizeValue = 40;
                        stock.Quantity = quantity;
                        Core.Context.ProductStock.Add(stock);
                    }
                }

                Core.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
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
