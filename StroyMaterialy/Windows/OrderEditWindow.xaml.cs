using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using StroyMaterialy.Data;
using StroyMaterialy.Models;

namespace StroyMaterialy.Windows
{
    public partial class OrderEditWindow : Window
    {
        private readonly int? _orderId;

        public OrderEditWindow(int? orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            WindowHeading.Text = orderId.HasValue ? "Редактирование заказа" : "Добавление заказа";
            Title = WindowHeading.Text;
            LoadLists();
            if (orderId.HasValue) LoadOrder(orderId.Value);
            else PrepareNewOrder();
        }

        private void LoadLists()
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    ClientComboBox.ItemsSource = context.Users.Include(item => item.Role)
                        .Where(item => item.Role.Name == "Авторизированный клиент")
                        .OrderBy(item => item.FullName).ToList();
                    PickupPointComboBox.ItemsSource = context.PickupPoints.OrderBy(item => item.PickupPointId).ToList();
                    ProductComboBox.ItemsSource = context.Products.OrderBy(item => item.Article).ToList();
                }
                if (ClientComboBox.Items.Count > 0) ClientComboBox.SelectedIndex = 0;
                if (PickupPointComboBox.Items.Count > 0) PickupPointComboBox.SelectedIndex = 0;
                if (ProductComboBox.Items.Count > 0) ProductComboBox.SelectedIndex = 0;
                StatusComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить данные для заказа.\n" + ex.GetBaseException().Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrepareNewOrder()
        {
            OrderIdTextBox.Text = "Назначится автоматически";
            OrderDatePicker.SelectedDate = DateTime.Today;
            DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(7);
            QuantityTextBox.Text = "1";
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    int maxCode = context.Orders.Select(item => (int?)item.ReceiveCode).Max() ?? 900;
                    ReceiveCodeTextBox.Text = (maxCode + 1).ToString();
                }
            }
            catch
            {
                ReceiveCodeTextBox.Text = "901";
            }
        }

        private void LoadOrder(int orderId)
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    CustomerOrder order = context.Orders.Include("Items")
                        .FirstOrDefault(item => item.OrderId == orderId);
                    if (order == null)
                    {
                        MessageBox.Show("Заказ не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        Close();
                        return;
                    }
                    OrderIdTextBox.Text = order.OrderId.ToString();
                    ClientComboBox.SelectedValue = order.ClientId;
                    PickupPointComboBox.SelectedValue = order.PickupPointId;
                    OrderDatePicker.SelectedDate = order.OrderDate;
                    DeliveryDatePicker.SelectedDate = order.DeliveryDate;
                    ReceiveCodeTextBox.Text = order.ReceiveCode.ToString();
                    foreach (ComboBoxItem item in StatusComboBox.Items)
                    {
                        if (item.Content.ToString() == order.Status) StatusComboBox.SelectedItem = item;
                    }
                    ProductComboBox.IsEnabled = false;
                    QuantityTextBox.IsReadOnly = true;
                    if (order.Items.Count > 0)
                    {
                        OrderItem firstItem = order.Items.First();
                        ProductComboBox.SelectedValue = firstItem.Article;
                        QuantityTextBox.Text = firstItem.Quantity.ToString();
                    }
                    ItemsHintTextBlock.Text = "Состав сохранённого заказа не изменяется при редактировании его реквизитов.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить заказ.\n" + ex.GetBaseException().Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedValue == null || PickupPointComboBox.SelectedValue == null || OrderDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите клиента, пункт выдачи и дату заказа.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (DeliveryDatePicker.SelectedDate.HasValue && DeliveryDatePicker.SelectedDate.Value.Date < OrderDatePicker.SelectedDate.Value.Date)
            {
                MessageBox.Show("Дата доставки не может быть раньше даты заказа.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int quantity = 1;
            string article = ProductComboBox.SelectedValue as string;
            if (!_orderId.HasValue)
            {
                if (string.IsNullOrWhiteSpace(article) || !int.TryParse(QuantityTextBox.Text.Trim(), out quantity) || quantity <= 0)
                {
                    MessageBox.Show("Для нового заказа выберите товар и укажите положительное целое количество.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    CustomerOrder order;
                    if (_orderId.HasValue)
                    {
                        order = context.Orders.FirstOrDefault(item => item.OrderId == _orderId.Value);
                        if (order == null)
                        {
                            MessageBox.Show("Заказ больше не существует. Обновите список.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }
                    else
                    {
                        order = new CustomerOrder();
                        order.ReceiveCode = int.Parse(ReceiveCodeTextBox.Text);
                        context.Orders.Add(order);
                    }

                    order.ClientId = Convert.ToInt32(ClientComboBox.SelectedValue);
                    order.PickupPointId = Convert.ToInt32(PickupPointComboBox.SelectedValue);
                    order.OrderDate = OrderDatePicker.SelectedDate.Value.Date;
                    order.DeliveryDate = DeliveryDatePicker.SelectedDate.HasValue ? DeliveryDatePicker.SelectedDate.Value.Date : (DateTime?)null;
                    ComboBoxItem statusItem = StatusComboBox.SelectedItem as ComboBoxItem;
                    order.Status = statusItem == null ? "Новый" : statusItem.Content.ToString();

                    if (!_orderId.HasValue)
                    {
                        order.Items.Add(new OrderItem { Article = article, Quantity = quantity });
                    }
                    context.SaveChanges();
                }
                MessageBox.Show("Данные заказа сохранены.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ.\n" + ex.GetBaseException().Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
