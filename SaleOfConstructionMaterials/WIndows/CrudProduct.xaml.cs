using Microsoft.Win32;
using SaleOfConstructionMaterials;
using SaleOfConstructionMaterials.Error;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SaleOfConstructionMaterials.WIndows
{
    /// <summary>
    /// Логика взаимодействия для CrudProduct.xaml
    /// </summary>
    public partial class CrudProduct : Window
    {
        private string _selectedNewFilePath = null; //путь к новому файлу
        private string _currentSavedFilePath = null; //путь к текущему сохраненному файлу
        private readonly string _imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image");
        private Products _currentProduct;
        public CrudProduct(Products products)
        {
            InitializeComponent();
            _currentProduct = products ?? new Products();
            _currentSavedFilePath = _currentProduct.Image;
            LoadData();
            FillFields();
        }
        private void LoadData()
        {
            cmbCategory.ItemsSource = Core.Context.Category.ToList();
            cmbManufacturer.ItemsSource = Core.Context.Manufacturers.ToList();
            cmbSupplier.ItemsSource = Core.Context.Suppliers.ToList();
        }
        private void FillFields()
        {
            if (!string.IsNullOrEmpty(_currentSavedFilePath))
            {
                string fileName = Path.GetFileName(_currentSavedFilePath);
                DisplayImage(Path.Combine(_imagesFolder, fileName));
            }


            if (_currentProduct.IDProduct > 0)
            {
                spID.Visibility = Visibility.Visible;
                txtID.Text = _currentProduct.IDProduct.ToString();
                txtImage.Text = _currentProduct.Image ?? string.Empty;
                txtName.Text = _currentProduct.Name;
                cmbCategory.SelectedValue = _currentProduct.IDGategori;
                txtDescription.Text = _currentProduct.Description;
                cmbManufacturer.SelectedValue = _currentProduct.IDManufacturers;
                cmbSupplier.SelectedValue = _currentProduct.IDSuppliers;
                txtPrice.Text = _currentProduct.Price.ToString();
                txtUnit.Text = _currentProduct.Unit.ToString();
                txtQuantity.Text = _currentProduct.Quantity.ToString();
                txtDiscount.Text = _currentProduct.Discount.ToString();
            }
            else
            {
                spID.Visibility = Visibility.Collapsed;
                txtUnit.Text = "шт.";
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                cmbCategory.SelectedValue == null ||
                cmbManufacturer.SelectedValue == null ||
                cmbSupplier.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtUnit.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                Message.MessageHelper.ShowError("Заполните обязательные поля!");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                Message.MessageHelper.ShowError("Цена должна быть числом больше 0");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                Message.MessageHelper.ShowError("Количество товара не может быть отрицательным");
                return;
            }

            if (!double.TryParse(txtDiscount.Text, out double discount) || discount < 0 || discount >= 100)
            {
                Message.MessageHelper.ShowError("Скидка должна быть числом не меньше 0 и не больше 100");
                return;
            }

            if (!string.IsNullOrEmpty(_selectedNewFilePath))
            {
                try
                {
                    if (!(ImgPreview.Source is BitmapImage previewBitmap))
                    {
                        Message.MessageHelper.ShowError("Не удалось загрузить изображение для сохранения.");
                        return;
                    }
                    if (previewBitmap.PixelWidth > 300 || previewBitmap.PixelHeight > 200)
                    {
                        Message.MessageHelper.ShowError(
                            $"Размер изображения ({previewBitmap.PixelWidth}x{previewBitmap.PixelHeight} px) превышает лимит 300x200 пикселей. Выберите другое изображение.");
                        return;
                    }
                    if (!Directory.Exists(_imagesFolder))
                    {
                        Directory.CreateDirectory(_imagesFolder);
                    }
                    string fileName = Path.GetFileName(_selectedNewFilePath);
                    string destinationPath = Path.Combine(_imagesFolder, fileName);
                    if (!string.IsNullOrWhiteSpace(_currentSavedFilePath) &&
                    !string.Equals(Path.GetFileName(_currentSavedFilePath), "picture.png", StringComparison.OrdinalIgnoreCase))
                    {
                        string oldImagePath = Path.Combine(_imagesFolder, Path.GetFileName(_currentSavedFilePath));
                        if (File.Exists(oldImagePath) && !string.Equals(Path.GetFullPath(destinationPath), Path.GetFullPath(oldImagePath), StringComparison.OrdinalIgnoreCase))
                        {
                            File.Delete(oldImagePath);
                        }
                    }
                    var encoder = new JpegBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(ImgPreview.Source as BitmapImage));

                    using (var stream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        encoder.Save(stream);
                    }
                }
                catch (Exception ex)
                {
                    Message.MessageHelper.ShowError($"Ошибка при сохранении изображения: {ex.Message}");
                    return;
                }
            }
            _currentProduct.Name = txtName.Text.Trim();
            _currentProduct.Artikul = null;
            _currentProduct.Description = txtDescription.Text.Trim();
            _currentProduct.Image = string.IsNullOrWhiteSpace(txtImage.Text) ? null : txtImage.Text.Trim();
            _currentProduct.IDGategori = (int)cmbCategory.SelectedValue;
            _currentProduct.IDManufacturers = (int)cmbManufacturer.SelectedValue;
            _currentProduct.IDSuppliers = (int)cmbSupplier.SelectedValue;
            _currentProduct.Price = (double)price;
            _currentProduct.Unit = txtUnit.Text.Trim();
            _currentProduct.Quantity = quantity;
            _currentProduct.Discount = discount;

            if (_currentProduct.IDProduct == 0)
            {
                Core.Context.Products.Add(_currentProduct);
            }

            try
            {
                Core.Context.SaveChanges();
                Message.MessageHelper.ShowInfo("Данные успешно сохранены!");
                Close();
            }
            catch (Exception ex)
            {
                Message.MessageHelper.ShowError($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            _selectedNewFilePath = null;
            Close();
        }

        private void BtnDowlound_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Title = "Выберите изображение",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                BitmapImage tempBitmap = new BitmapImage();
                tempBitmap.BeginInit();
                tempBitmap.UriSource = new Uri(openFileDialog.FileName);
                tempBitmap.CacheOption = BitmapCacheOption.OnLoad;
                tempBitmap.EndInit();

                // Ограничение на размер изображения: максимум 300x200 пикселей
                if (tempBitmap.PixelWidth > 300 || tempBitmap.PixelHeight > 200)
                {
                    Message.MessageHelper.ShowError(
                        $"Размер изображения ({tempBitmap.PixelWidth}x{tempBitmap.PixelHeight} px) превышает допустимый лимит 300x200 пикселей. Выберите файл меньшего размера.");
                    return;
                }
                _selectedNewFilePath = openFileDialog.FileName;
                txtImage.Text = Path.GetFileName(_selectedNewFilePath);
                DisplayImage(_selectedNewFilePath);
            }
        }
        /// <summary>
        /// Загружает изображение по указанному пути и отображает его в элементе предпросмотра <c>ImgPreview</c>.
        /// Если путь пустой или файл не существует, очищает текущее изображение.
        /// </summary>
        /// <param name="FileName">Полный путь к файлу изображения.</param>
        private void DisplayImage(string FileName)
        {
            if (string.IsNullOrWhiteSpace(FileName) || !File.Exists(FileName))
            {
                ImgPreview.Source = null;
                return;
            }
            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(FileName);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();

            ImgPreview.Source = bitmap;
        }
    }
}
