using SalesToys;
using SalesToys.WIndow;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using SalesToys.Error;

namespace SalesToys.Pages
{
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            LoadData();
            UserRole();
        }
        private void UserRole()
        {
            if(UserData.users.IDRoles == 1)
            {
               TovarPanel.Visibility = Visibility.Visible;
            }
            else
            {
                TovarPanel.Visibility = Visibility.Collapsed;
            }
        }
        private void LoadData()
        {
            lstOrders.ItemsSource = Core.Context.Orders.ToList();
        }

        private void ButtonAddOrder_Click(object sender, RoutedEventArgs e)
        {
            var crudOrder = new CrudOrders(null);
            crudOrder.ShowDialog();

            LoadData();
        }
        /// <summary>
        /// Обрабатывает нажатие кнопки удаления заказа.
        /// </summary>
        /// <param name="sender">Источник события (кнопка удаления заказа).</param>
        /// <param name="e">Данные события маршрутизации.</param>
        private void ButtonDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var order = lstOrders.SelectedItem as Orders;
            if (order == null)
            {
                Message.MessageHelper.ShowError("Сначала выберите заказ!");
                return;
            }
            if (Message.MessageHelper.ShowConfirmation($"Вы уверены в удалении заказа №{order.IDOrder}?"))
            {
                try
                {
                    var orderProducts = Core.Context.OrderProduct.Where(op => op.IDOrder == order.IDOrder).ToList();
                    Core.Context.OrderProduct.RemoveRange(orderProducts);
                    Core.Context.Orders.Remove(order);

                    Core.Context.SaveChanges();
                    Message.MessageHelper.ShowInfo($"Заказ {order.IDOrder} успешно удалён");
                    LoadData();
                }
                catch (Exception ex)
                {
                    Message.MessageHelper.ShowError($"Ошибка при удалении: {ex.Message}");
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void lstOrders_SelectionChanged(object sender, MouseButtonEventArgs e)
        {
            if (UserData.users == null || UserData.users.IDRoles != 1)
                return;

            var selectedTovar = lstOrders.SelectedItem as Orders;
            if (selectedTovar == null || selectedTovar == null)
                return;

            var crudOrder = new CrudOrders(selectedTovar);
            crudOrder.ShowDialog();
            LoadData();
        }
    }
}
