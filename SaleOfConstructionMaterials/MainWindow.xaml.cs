using SaleOfConstructionMaterials.Pages;
using System;
using System.Collections.Generic;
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

namespace SaleOfConstructionMaterials
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }
        /// <summary>
        /// Обновляет ФИО пользователя и видимость кнопок навигации при переходе между страницами.
        /// Также обновляет Title
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные навигации.</param>
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (UserData.users == null)
            {
                txtFIO.Text = string.Empty;
                BtnExit.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtFIO.Text = UserData.users.FIO;
                BtnExit.Visibility = Visibility.Visible;
            }
            if (UserData.users != null && e.Content is GatalogPage)
            {
                btn_Back.Visibility = Visibility.Collapsed;
            }
            else if (e.Content is LoginPage)
            {
                btn_Back.Visibility = Visibility.Collapsed;
            }
            else if (MainFrame.CanGoBack)
            {
                btn_Back.Visibility = Visibility.Visible;
            }
            else
            {
                btn_Back.Visibility = Visibility.Collapsed;
            }
            if (e.Content is Page page)
            {
                Title = page.Title;
            }
        }
        private void BtnBackLogin_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из системы?", "Выход", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                UserData.users = null;
                MainFrame.Navigate(new LoginPage());
            }
        }
        private void btn_Back_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.GoBack();
        }
    }
}
