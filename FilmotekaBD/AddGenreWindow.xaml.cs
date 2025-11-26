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
    /// Логика взаимодействия для AddGenreWindow.xaml
    /// </summary>
    public partial class AddGenreWindow : Window
    {
        public AddGenreWindow()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация данных
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите название жанра.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtName.Focus();
                    return;
                }

                string genreName = txtName.Text.Trim();

                // Проверка на уникальность названия жанра
                using (var context = new FilmLibraryBdContext())
                {
                    bool genreExists = context.Genres
                        .Any(g => g.Name.ToLower() == genreName.ToLower());

                    if (genreExists)
                    {
                        MessageBox.Show("Жанр с таким названием уже существует.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        txtName.Focus();
                        txtName.SelectAll();
                        return;
                    }
                }

                // Создаем новый жанр
                var newGenre = new Genre
                {
                    Name = genreName,
                    Description = txtDescription.Text.Trim()
                };

                // Сохраняем в базу данных
                using (var context = new FilmLibraryBdContext())
                {
                    context.Genres.Add(newGenre);
                    context.SaveChanges();
                }

                MessageBox.Show("Жанр успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show($"Ошибка базы данных при сохранении жанра: {dbEx.InnerException?.Message ?? dbEx.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении жанра: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отмена
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        // Автоматический выбор текста при фокусе на поле названия
        private void txtName_GotFocus(object sender, RoutedEventArgs e)
        {
            txtName.SelectAll();
        }
    }
}

