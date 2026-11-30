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
using SalesToys.Error;

namespace SalesToys.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void ButtonAuth_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if(string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                Message.MessageHelper.ShowError("Заполните все поля!");
                return;
            }
            var human = Core.Context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
            if(human == null)
            {
                Message.MessageHelper.ShowError("Неверный логин или пароль!");
                return;
            }

            UserData.users = human;
            NavigationService.Navigate(new GatalogPage());
        }

        private void ButtonTovar_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GatalogPage());
        }

        private void RegisterLink_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPag());
        }
    }
}
