using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using StroyMaterialy.Data;
using StroyMaterialy.Models;
using StroyMaterialy.Windows;

namespace StroyMaterialy
{
    public partial class MainWindow : Window
    {
        private const string AdminRole = "Администратор";
        private const string ManagerRole = "Менеджер";
        private const string ClientRole = "Авторизированный клиент";

        private List<ProductListItem> _allProducts = new List<ProductListItem>();
        private string _currentRole = "Гость";
        private int? _currentUserId;
        private bool _updatingFilters;
        private bool _catalogLoaded;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordInput.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                User user;
                using (AppDbContext context = new AppDbContext())
                {
                    user = context.Users.Include(item => item.Role)
                        .FirstOrDefault(item => item.Login == login && item.Password == password);
                }

                if (user == null)
                {
                    MessageBox.Show("Пользователь с таким логином и паролем не найден. Проверьте данные и повторите попытку.", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                OpenWorkspace(user);
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            OpenWorkspace(null);
        }

        private void OpenWorkspace(User user)
        {
            _currentUserId = user == null ? (int?)null : user.UserId;
            _currentRole = user == null ? "Гость" : (user.Role == null ? string.Empty : user.Role.Name);
            CurrentUserText.Text = user == null ? "Гость" : user.FullName + " · " + _currentRole;

            LoginPanel.Visibility = Visibility.Collapsed;
            WorkspacePanel.Visibility = Visibility.Visible;
            NavigationPanel.Visibility = Visibility.Visible;
            OrdersNavigationButton.Visibility = _currentRole == AdminRole || _currentRole == ManagerRole ? Visibility.Visible : Visibility.Collapsed;
            ProductSearchPanel.Visibility = _currentRole == AdminRole || _currentRole == ManagerRole ? Visibility.Visible : Visibility.Collapsed;
            ProductAdminActionsPanel.Visibility = _currentRole == AdminRole ? Visibility.Visible : Visibility.Collapsed;
            OrderAdminActionsPanel.Visibility = _currentRole == AdminRole ? Visibility.Visible : Visibility.Collapsed;

            ShowProductsView();
            LoadProducts();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _currentUserId = null;
            _currentRole = "Гость";
            _allProducts.Clear();
            _catalogLoaded = false;
            ProductsGrid.ItemsSource = null;
            OrdersGrid.ItemsSource = null;
            LoginTextBox.Clear();
            PasswordInput.Clear();
            WorkspacePanel.Visibility = Visibility.Collapsed;
            NavigationPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }

        private void LoadProducts()
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    List<Product> products = context.Products
                        .Include(item => item.Category)
                        .Include(item => item.Manufacturer)
                        .Include(item => item.Supplier)
                        .Include(item => item.Unit)
                        .OrderBy(item => item.Name)
                        .ToList();

                    _allProducts = products.Select(item => new ProductListItem
                    {
                        Article = item.Article,
                        Name = item.Name,
                        CategoryName = item.Category.Name,
                        Description = item.Description,
                        ManufacturerName = item.Manufacturer.Name,
                        SupplierName = item.Supplier.Name,
                        UnitName = item.Unit.Name,
                        Price = item.Price,
                        FinalPrice = item.Price - item.Price * item.DiscountPercent / 100m,
                        StockQuantity = item.StockQuantity,
                        DiscountPercent = item.DiscountPercent,
                        PhotoPath = item.PhotoPath
                    }).ToList();

                    List<SupplierFilterOption> supplierOptions = new List<SupplierFilterOption>();
                    supplierOptions.Add(new SupplierFilterOption { SupplierId = null, Name = "Все поставщики" });
                    supplierOptions.AddRange(context.Suppliers.OrderBy(item => item.Name).Select(item => new SupplierFilterOption
                    {
                        SupplierId = item.SupplierId,
                        Name = item.Name
                    }).ToList());

                    _updatingFilters = true;
                    SupplierFilterComboBox.ItemsSource = supplierOptions;
                    SupplierFilterComboBox.SelectedIndex = 0;
                    SortComboBox.SelectedIndex = 0;
                    SearchTextBox.Clear();
                    _updatingFilters = false;
                }

                _catalogLoaded = true;
                ApplyProductFilters();
            }
            catch (Exception ex)
            {
                _catalogLoaded = false;
                ProductsGrid.ItemsSource = null;
                ShowDatabaseError(ex);
            }
        }

        private void ApplyProductFilters()
        {
            if (!_catalogLoaded)
            {
                return;
            }

            IEnumerable<ProductListItem> filtered = _allProducts;
            bool canSearch = _currentRole == AdminRole || _currentRole == ManagerRole;

            if (canSearch)
            {
                string search = SearchTextBox.Text == null ? string.Empty : SearchTextBox.Text.Trim();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    string text = search.ToLowerInvariant();
                    filtered = filtered.Where(item =>
                        ContainsText(item.Article, text) ||
                        ContainsText(item.Name, text) ||
                        ContainsText(item.Description, text) ||
                        ContainsText(item.CategoryName, text) ||
                        ContainsText(item.ManufacturerName, text) ||
                        ContainsText(item.SupplierName, text) ||
                        ContainsText(item.UnitName, text));
                }

                SupplierFilterOption supplier = SupplierFilterComboBox.SelectedItem as SupplierFilterOption;
                if (supplier != null && supplier.SupplierId.HasValue)
                {
                    filtered = filtered.Where(item => item.SupplierName == supplier.Name);
                }

                ComboBoxItem sortItem = SortComboBox.SelectedItem as ComboBoxItem;
                string sort = sortItem == null ? string.Empty : sortItem.Content.ToString();
                switch (sort)
                {
                    case "Цена: по возрастанию":
                        filtered = filtered.OrderBy(item => item.Price);
                        break;
                    case "Цена: по убыванию":
                        filtered = filtered.OrderByDescending(item => item.Price);
                        break;
                    case "Остаток: по возрастанию":
                        filtered = filtered.OrderBy(item => item.StockQuantity);
                        break;
                    case "Остаток: по убыванию":
                        filtered = filtered.OrderByDescending(item => item.StockQuantity);
                        break;
                }
            }

            ProductsGrid.ItemsSource = filtered.ToList();
        }

        private bool ContainsText(string source, string search)
        {
            return !string.IsNullOrEmpty(source) && source.ToLowerInvariant().Contains(search);
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_updatingFilters) ApplyProductFilters();
        }

        private void SupplierFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_updatingFilters) ApplyProductFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_updatingFilters) ApplyProductFilters();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            _updatingFilters = true;
            SearchTextBox.Clear();
            if (SupplierFilterComboBox.Items.Count > 0) SupplierFilterComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndex = 0;
            _updatingFilters = false;
            ApplyProductFilters();
        }

        private void ProductsNavigationButton_Click(object sender, RoutedEventArgs e)
        {
            ShowProductsView();
            LoadProducts();
        }

        private void OrdersNavigationButton_Click(object sender, RoutedEventArgs e)
        {
            ShowOrdersView();
            LoadOrders();
        }

        private void ShowProductsView()
        {
            ProductsView.Visibility = Visibility.Visible;
            OrdersView.Visibility = Visibility.Collapsed;
            PageTitle.Text = "Каталог товаров";
            PageSubtitle.Text = "Актуальные цены, скидки и наличие";
        }

        private void ShowOrdersView()
        {
            ProductsView.Visibility = Visibility.Collapsed;
            OrdersView.Visibility = Visibility.Visible;
            PageTitle.Text = "Заказы";
            PageSubtitle.Text = _currentRole == AdminRole ? "Просмотр и управление заказами" : "Просмотр заказов";
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            ProductEditWindow window = new ProductEditWindow(null);
            window.Owner = this;
            if (window.ShowDialog() == true) LoadProducts();
        }

        private void EditProductButton_Click(object sender, RoutedEventArgs e)
        {
            OpenSelectedProductForEdit();
        }

        private void ProductsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_currentRole == AdminRole) OpenSelectedProductForEdit();
        }

        private void OpenSelectedProductForEdit()
        {
            ProductListItem selected = ProductsGrid.SelectedItem as ProductListItem;
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите товар в таблице.", "Редактирование товара", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            ProductEditWindow window = new ProductEditWindow(selected.Article);
            window.Owner = this;
            if (window.ShowDialog() == true) LoadProducts();
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            ProductListItem selected = ProductsGrid.SelectedItem as ProductListItem;
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите товар.", "Удаление товара", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show("Удалить товар " + selected.Name + "?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    bool usedInOrders = context.OrderItems.Any(item => item.Article == selected.Article);
                    if (usedInOrders)
                    {
                        MessageBox.Show("Этот товар присутствует в заказе и не может быть удалён.", "Удаление запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Product product = context.Products.FirstOrDefault(item => item.Article == selected.Article);
                    if (product != null)
                    {
                        context.Products.Remove(product);
                        context.SaveChanges();
                    }
                }
                LoadProducts();
                MessageBox.Show("Товар удалён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void LoadOrders()
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    List<CustomerOrder> orders = context.Orders
                        .Include(item => item.Client)
                        .Include(item => item.PickupPoint)
                        .Include("Items.Product")
                        .OrderByDescending(item => item.OrderDate)
                        .ToList();

                    List<OrderListItem> list = orders.Select(item => new OrderListItem
                    {
                        OrderId = item.OrderId,
                        ArticlesSummary = string.Join(", ", item.Items.Select(orderItem => orderItem.Article + " × " + orderItem.Quantity)),
                        ClientName = item.Client.FullName,
                        PickupAddress = item.PickupPoint.Address,
                        OrderDate = item.OrderDate,
                        DeliveryDate = item.DeliveryDate,
                        ReceiveCode = item.ReceiveCode,
                        Status = item.Status
                    }).ToList();
                    OrdersGrid.ItemsSource = list;
                }
            }
            catch (Exception ex)
            {
                OrdersGrid.ItemsSource = null;
                ShowDatabaseError(ex);
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OrderEditWindow window = new OrderEditWindow(null);
            window.Owner = this;
            if (window.ShowDialog() == true) LoadOrders();
        }

        private void EditOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OrderListItem selected = OrdersGrid.SelectedItem as OrderListItem;
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите заказ.", "Редактирование заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            OrderEditWindow window = new OrderEditWindow(selected.OrderId);
            window.Owner = this;
            if (window.ShowDialog() == true) LoadOrders();
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OrderListItem selected = OrdersGrid.SelectedItem as OrderListItem;
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите заказ.", "Удаление заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (MessageBox.Show("Удалить заказ №" + selected.OrderId + "?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    CustomerOrder order = context.Orders.FirstOrDefault(item => item.OrderId == selected.OrderId);
                    if (order != null)
                    {
                        context.Orders.Remove(order);
                        context.SaveChanges();
                    }
                }
                LoadOrders();
                MessageBox.Show("Заказ удалён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void ShowDatabaseError(Exception ex)
        {
            string message = ex.GetBaseException().Message;
            MessageBox.Show("Не удалось получить данные из базы данных.\n\n" + message +
                "\n\nПроверьте, что SQL-скрипт StroyMaterialyDB.sql выполнен, база StroyMaterialyDB существует, а имя сервера в App.config верное.",
                "Ошибка работы с базой данных", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
