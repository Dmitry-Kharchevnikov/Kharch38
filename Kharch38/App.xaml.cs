using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Kharch38
{
  
    public partial class App : Application
    {
            private List<User> users = new List<User>
        {
            new User { Name = "Анна Петрова", Type = "Администратор", Login = "anna_p", IsBlocked = false },
            new User { Name = "Иван Смирнов", Type = "Модератор", Login = "ivan_s", IsBlocked = true },
            new User { Name = "Елена Козлова", Type = "Пользователь", Login = "elena_k", IsBlocked = false }
        };

            public MainWindow()
            {
                InitializeComponent();
                LoadAllUsers(); 
            }
            public class User
            {
                public string Name { get; set; }
                public string Type { get; set; }
                public string Login { get; set; }
                public bool IsBlocked { get; set; }

                public override string ToString()
                {
                    return $"Имя: {Name}\nТип: {Type}\nЛогин: {Login}\nЗаблокирован: {(IsBlocked ? "Да" : "Нет")}\n" + new string('-', 40) + "\n";
                }
            }
            private void LoadAllUsers()
            {
                txtMain.Text = "";
                foreach (var user in users)
                {
                    txtMain.Text += user.ToString();
                }
            }
            private void MenuItem_Click(object sender, RoutedEventArgs e)
            {
                var menuItem = sender as MenuItem;
                string header = menuItem?.Header.ToString();

                switch (header)
                {
                    case "Имя":
                        txtMain.Text = string.Join("\n", users.Select(u => $"Имя: {u.Name}"));
                        break;
                    case "Типы":
                        txtMain.Text = string.Join("\n", users.Select(u => $"Тип: {u.Type}"));
                        break;
                    case "Логин":
                        txtMain.Text = string.Join("\n", users.Select(u => $"Логин: {u.Login}"));
                        break;
                    case "Заблокирован":
                        txtMain.Text = string.Join("\n", users.Select(u => $"Заблокирован: {(u.IsBlocked ? "Да" : "Нет")}"));
                        break;
                }
            }
            private void BtnAddUser_Click(object sender, RoutedEventArgs e)
            {
               
                var inputDialog = new InputDialog("Добавить пользователя", "Введите имя нового пользователя:");
                if (inputDialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(inputDialog.Answer))
                {
                    users.Add(new User
                    {
                        Name = inputDialog.Answer,
                        Type = "Пользователь",
                        Login = inputDialog.Answer.ToLower().Replace(" ", "_"),
                        IsBlocked = false
                    });

                    MessageBox.Show($"Пользователь '{inputDialog.Answer}' добавлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadAllUsers();
                }
            }

            private void BtnEdit_Click(object sender, RoutedEventArgs e)
            {
                var inputDialog = new InputDialog("Редактировать", "Введите логин пользователя для редактирования:");
                if (inputDialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(inputDialog.Answer))
                {
                    var user = users.FirstOrDefault(u => u.Login == inputDialog.Answer);
                    if (user != null)
                    {
                        var editDialog = new InputDialog("Редактировать пользователя", $"Текущее имя: {user.Name}\nВведите новое имя:");
                        if (editDialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(editDialog.Answer))
                        {
                            user.
    


Name = editDialog.Answer;
                            MessageBox.Show($"Пользователь обновлён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadAllUsers();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Пользователь не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }

          "
            private void BtnSave_Click(object sender, RoutedEventArgs e)
            {
                
                MessageBox.Show("Изменения сохранены в памяти приложения.", "Сохранено", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        public partial class InputDialog : Window
        {
            public string Answer { get; private set; }

            public InputDialog(string title, string prompt)
            {
                Title = title;
                Width = 350;
                Height = 180;
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
                ResizeMode = ResizeMode.NoResize;

                var grid = new Grid();
                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                var label = new TextBlock { Text = prompt, Margin = new Thickness(10), TextWrapping = TextWrapping.Wrap };
                Grid.SetRow(label, 0);

                var textBox = new TextBox { Margin = new Thickness(10), Height = 28 };
                Grid.SetRow(textBox, 1);

                var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(10) };
                var okButton = new Button { Content = "OK", Width = 75, Margin = new Thickness(5, 0, 0, 0) };
                var cancelButton = new Button { Content = "Отмена", Width = 75, Margin = new Thickness(5, 0, 0, 0) };

                okButton.Click += (s, e) =>
                {
                    Answer = textBox.Text;
                    DialogResult = true;
                    Close();
                };

                cancelButton.Click += (s, e) =>
                {
                    DialogResult = false;
                    Close();
                };

                buttonPanel.Children.Add(cancelButton);
                buttonPanel.Children.Add(okButton);
                Grid.SetRow(buttonPanel, 2);

                grid.Children.Add(label);
                grid.Children.Add(textBox);
                grid.Children.Add(buttonPanel);

                Content = grid;
            }
        }
    }

