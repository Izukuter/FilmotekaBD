using FilmotekaBD.ModelsDB;
using Microsoft.EntityFrameworkCore;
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

namespace FilmotekaBD
{
    /// <summary>
    /// Логика взаимодействия для AddActorWindow.xaml
    /// </summary>
    public partial class AddActorWindow : Window
    {
        public AddActorWindow()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация данных
                if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    MessageBox.Show("Введите имя актёра.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtFirstName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("Введите фамилию актёра.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtLastName.Focus();
                    return;
                }

                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();

                // Проверка на существование актера с таким же именем и фамилией
                using (var context = new FilmLibraryBdContext())
                {
                    bool actorExists = context.Actors
                        .Any(a => a.FirstName.ToLower() == firstName.ToLower() &&
                                 a.LastName.ToLower() == lastName.ToLower());

                    if (actorExists)
                    {
                        MessageBox.Show("Актёр с таким именем и фамилией уже существует.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        txtFirstName.Focus();
                        txtFirstName.SelectAll();
                        return;
                    }
                }

                // Обработка даты рождения - преобразование DateTime? в DateOnly?
                DateOnly? birthDate = null;
                if (dpBirthDate.SelectedDate.HasValue)
                {
                    var selectedDate = dpBirthDate.SelectedDate.Value;

                    // Дополнительная валидация даты рождения
                    if (selectedDate > DateTime.Today)
                    {
                        MessageBox.Show("Дата рождения не может быть в будущем.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        dpBirthDate.Focus();
                        return;
                    }

                    // Преобразуем DateTime в DateOnly
                    birthDate = DateOnly.FromDateTime(selectedDate);
                }

                // Создаем нового актера
                var newActor = new Actor
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Country = string.IsNullOrWhiteSpace(txtCountry.Text) ? null : txtCountry.Text.Trim(),
                    BirthDate = birthDate
                };

                // Сохраняем в базу данных
                using (var context = new FilmLibraryBdContext())
                {
                    context.Actors.Add(newActor);
                    context.SaveChanges();
                }

                MessageBox.Show("Актёр успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show($"Ошибка базы данных при сохранении актёра: {dbEx.InnerException?.Message ?? dbEx.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении актёра: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отмена
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        // Автоматический выбор текста при фокусе на полях
        private void txtFirstName_GotFocus(object sender, RoutedEventArgs e)
        {
            txtFirstName.SelectAll();
        }

        private void txtLastName_GotFocus(object sender, RoutedEventArgs e)
        {
            txtLastName.SelectAll();
        }

        private void txtCountry_GotFocus(object sender, RoutedEventArgs e)
        {
            txtCountry.SelectAll();
        }
    }
}

