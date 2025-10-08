using System;
using System.Data.Entity;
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


namespace Kharch38
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль");
                return;
            }
            using (var context = new KharchevnikovEntities1())
            {
                var user = await context.Users
                .Where(u => u.username == username)
                .FirstOrDefaultAsync();

                if (user == null)
                {
                    MessageBox.Show("Неправильный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (user.Islocked.HasValue && user.Islocked.Value)
                {
                    MessageBox.Show("Вы заблакирована, обратитесь, пожалуйста к администратору", "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (user.LastLoginDate.HasValue && (DateTime.Now - user.LastLoginDate.Value).TotalDays > 30 && user.role != "Admin")
                {
                    user.Islocked = true;
                    await context.SaveChangesAsync();
                    MessageBox.Show("Ваша учетная запись заблакированна из-за отсутствия входо более 30 дней" , "Доступ закрыт", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if(user.password == password)
                {
                    user.LastLoginDate = DateTime.Now;
                    user.FailedLoginAttempts = 0;
                    await context.SaveChangesAsync();
                    MessageBox.Show("Вы успешно авторизовались", "Добро пожаловать", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    if(user.IsFirstLogin.HasValue && user.IsFirstLogin.Value)
                    {
                        ChangePasswordP changePasswordWindow = new ChangePasswordP(user.id);
                        changePasswordWindow.Owner = this;
                        changePasswordWindow.ShowDialog();
                    }
                    else
                    {
                        if (user.role == "Admin")
                        {
                            Admin adminWindow = new Admin();
                            adminWindow.Show();
                        }
                        else
                        {
                            MainWindow userWindow = new MainWindow();
                            userWindow.Show();
                        }
                        this.Close();
                    }
                }
                else
                {
                    user.FailedLoginAttempts++;
                    if (user.FailedLoginAttempts == 3)
                    {
                        user.Islocked = true;
                        MessageBox.Show("Вы заблокированы после 3 неудачных попыток входа ", "Достпуп запрещен", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        int attamtsLeft = 3 - (user.FailedLoginAttempts ?? 0);
                        MessageBox.Show($"Неправильный логин и пароль. Осталось попыток: ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                    await context.SaveChangesAsync();

                }

            }
        }
    }
}



