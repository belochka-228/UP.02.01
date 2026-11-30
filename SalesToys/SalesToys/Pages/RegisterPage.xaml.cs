using SalesToys.Error;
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

namespace SalesToys.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegisterPag.xaml
    /// </summary>
    public partial class RegisterPag : Page
    {
        public RegisterPag()
        {
            InitializeComponent();
        }

        private void ButtonReg_Click(object sender, RoutedEventArgs e)
        {
            string fio =txtFIO.Text.Trim();
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;
            string password2 = txtPassword2.Password;

            if (string.IsNullOrWhiteSpace(fio) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(password2))
            {
                Message.MessageHelper.ShowError("Заполните все поля!");
                return;
            }
            var human = Core.Context.Users.Any(u => u.Login == login);
            if (human)
            {
                Message.MessageHelper.ShowError("Пользователь с данным логином существует!");
                return;
            }
            if(password != password2)
            {
                Message.MessageHelper.ShowError("Пароли не совпадают!");
            }
            var newUser = new Users
            {
                IDRoles = 3,
                FIO = fio,
                Login = login,
                Password = password
            };
            Core.Context.Users.Add(newUser);
            try
            {
                Core.Context.SaveChanges();
                Message.MessageHelper.ShowInfo("Успешная регистрация, теперь войдите!");
            }
            catch(Exception ex)
            {
                Message.MessageHelper.ShowError($"Ошибка при сохранении: {ex.Message}");
            }
            NavigationService.Navigate(new LoginPage());
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
