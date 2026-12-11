using Microsoft.Win32;
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using StroyMaterialy.Data;
using StroyMaterialy.Models;

namespace StroyMaterialy.Windows
{
    public partial class ProductEditWindow : Window
    {
        private readonly string _originalArticle;

        public ProductEditWindow(string article)
        {
            InitializeComponent();
            _originalArticle = article;
            WindowHeading.Text = string.IsNullOrWhiteSpace(article) ? "Добавление товара" : "Редактирование товара";
            Title = WindowHeading.Text;
            LoadLists();
            if (!string.IsNullOrWhiteSpace(article)) LoadProduct(article);
            else PhotoPathTextBox.Text = "путь к фото";
        }

        private void LoadLists()
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    CategoryComboBox.ItemsSource = context.Categories.OrderBy(item => item.Name).ToList();
                    ManufacturerComboBox.ItemsSource = context.Manufacturers.OrderBy(item => item.Name).ToList();
                    SupplierComboBox.ItemsSource = context.Suppliers.OrderBy(item => item.Name).ToList();
                    UnitComboBox.ItemsSource = context.Units.OrderBy(item => item.Name).ToList();
                }
                if (CategoryComboBox.Items.Count > 0) CategoryComboBox.SelectedIndex = 0;
                if (ManufacturerComboBox.Items.Count > 0) ManufacturerComboBox.SelectedIndex = 0;
                if (SupplierComboBox.Items.Count > 0) SupplierComboBox.SelectedIndex = 0;
                if (UnitComboBox.Items.Count > 0) UnitComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить справочники из базы данных.\n" + ex.GetBaseException().Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProduct(string article)
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    Product product = context.Products.FirstOrDefault(item => item.Article == article);
                    if (product == null)
                    {
                        MessageBox.Show("Выбранный товар не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        Close();
                        return;
                    }
                    ArticleTextBox.Text = product.Article;
                    ArticleTextBox.IsReadOnly = true;
                    NameTextBox.Text = product.Name;
                    CategoryComboBox.SelectedValue = product.CategoryId;
                    DescriptionTextBox.Text = product.Description;
                    ManufacturerComboBox.SelectedValue = product.ManufacturerId;
                    SupplierComboBox.SelectedValue = product.SupplierId;
                    UnitComboBox.SelectedValue = product.UnitId;
                    PriceTextBox.Text = product.Price.ToString("0.00", CultureInfo.CurrentCulture);
                    StockTextBox.Text = product.StockQuantity.ToString();
                    DiscountTextBox.Text = product.DiscountPercent.ToString();
                    PhotoPathTextBox.Text = product.PhotoPath;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить карточку товара.\n" + ex.GetBaseException().Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BrowsePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите фотографию товара";
            dialog.Filter = "Файлы изображений|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы|*.*";
            if (dialog.ShowDialog() == true) PhotoPathTextBox.Text = dialog.FileName;
        }

        private bool TryReadDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value) ||
                   decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string article = ArticleTextBox.Text.Trim();
            string name = NameTextBox.Text.Trim();
            decimal price;
            int stock;
            int discount;

            if (string.IsNullOrWhiteSpace(article) || string.IsNullOrWhiteSpace(name) || CategoryComboBox.SelectedValue == null ||
                ManufacturerComboBox.SelectedValue == null || SupplierComboBox.SelectedValue == null || UnitComboBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните артикул, наименование и все выпадающие списки.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!TryReadDecimal(PriceTextBox.Text.Trim(), out price) || price < 0)
            {
                MessageBox.Show("Цена должна быть числом и не может быть отрицательной.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(StockTextBox.Text.Trim(), out stock) || stock < 0)
            {
                MessageBox.Show("Количество на складе должно быть целым неотрицательным числом.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(DiscountTextBox.Text.Trim(), out discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    Product product;
                    if (string.IsNullOrWhiteSpace(_originalArticle))
                    {
                        if (context.Products.Any(item => item.Article == article))
                        {
                            MessageBox.Show("Товар с таким артикулом уже существует.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        product = new Product();
                        product.Article = article;
                        context.Products.Add(product);
                    }
                    else
                    {
                        product = context.Products.FirstOrDefault(item => item.Article == _originalArticle);
                        if (product == null)
                        {
                            MessageBox.Show("Товар не найден. Обновите список товаров.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }

                    product.Name = name;
                    product.CategoryId = Convert.ToInt32(CategoryComboBox.SelectedValue);
                    product.Description = DescriptionTextBox.Text.Trim();
                    product.ManufacturerId = Convert.ToInt32(ManufacturerComboBox.SelectedValue);
                    product.SupplierId = Convert.ToInt32(SupplierComboBox.SelectedValue);
                    product.Price = price;
                    product.UnitId = Convert.ToInt32(UnitComboBox.SelectedValue);
                    product.StockQuantity = stock;
                    product.DiscountPercent = discount;
                    product.PhotoPath = string.IsNullOrWhiteSpace(PhotoPathTextBox.Text) ? "путь к фото" : PhotoPathTextBox.Text.Trim();

                    context.SaveChanges();
                }
                MessageBox.Show("Данные товара сохранены.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить товар.\n" + ex.GetBaseException().Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
