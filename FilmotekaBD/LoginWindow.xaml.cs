using FilmotekaBD.ModelsDB;
using Microsoft.Data.SqlClient;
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
using System.Windows.Shapes;
using FilmotekaBD.ModelsDB;

namespace FilmotekaBD
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPassword.Focus();
                return;
            }

            // Определяем выбранную роль
            string selectedRole = rbUser.IsChecked == true ? "user" : "admin";
            string username = selectedRole; // Используем роль как имя пользователя

            try
            {
                using (var context = new FilmLibraryBdContext())
                {
                    var user = context.Users
                        .Where(u => u.Username == username && u.PasswordHash == password && u.Role == selectedRole)
                        .FirstOrDefault();

                    if (user != null)
                    {
                        var mainWin = new MainAppWindow(user.UserId, user.Role);
                        mainWin.Show();
                        this.Close();
                    }
                    else
                    {
                        string roleText = selectedRole == "user" ? "пользователя" : "администратора";
                        MessageBox.Show($"Неверный пароль для {roleText}.", "Ошибка авторизации",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        txtPassword.Focus();
                        txtPassword.SelectAll();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}",
                    "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Автоматическое выделение пароля при смене роли
        private void rbUser_Checked(object sender, RoutedEventArgs e)
        {
            txtPassword.Focus();
            txtPassword.SelectAll();
        }

        private void rbAdmin_Checked(object sender, RoutedEventArgs e)
        {
            txtPassword.Focus();
            txtPassword.SelectAll();
        }
    }
}

