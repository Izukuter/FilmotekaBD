using FilmotekaBD.ModelsDB;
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
    /// Логика взаимодействия для AddMovieWindow.xaml
    /// </summary>
    public partial class AddMovieWindow : Window
    {
        public AddMovieWindow()
        {
            InitializeComponent();
            LoadDirectors();
            LoadGenres();
        }
        private void LoadDirectors()
        {
            try
            {
                using (var context = new FilmLibraryBdContext())
                {
                    var directors = context.Directors
                        .OrderBy(d => d.LastName)
                        .ThenBy(d => d.FirstName)
                        .ToList();

                    cmbDirector.ItemsSource = directors;

                    // Добавляем пустой элемент для возможности не выбирать режиссера
                    cmbDirector.Items.Insert(0, new Director { DirectorId = 0, FirstName = "Не выбран", LastName = "" });
                    cmbDirector.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки режиссеров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Загрузка списка жанров
        private void LoadGenres()
        {
            try
            {
                using (var context = new FilmLibraryBdContext())
                {
                    var genres = context.Genres
                        .OrderBy(g => g.Name)
                        .ToList();

                    lstGenres.ItemsSource = genres;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки жанров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Сохранение фильма
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация данных
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Введите название фильма.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtTitle.Focus();
                    return;
                }

                if (!int.TryParse(txtReleaseYear.Text, out int releaseYear) || releaseYear < 1888 || releaseYear > DateTime.Now.Year + 5)
                {
                    MessageBox.Show("Введите корректный год выпуска (1888 - " + (DateTime.Now.Year + 5) + ").", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtReleaseYear.Focus();
                    return;
                }

                if (!int.TryParse(txtDuration.Text, out int duration) || duration <= 0)
                {
                    MessageBox.Show("Введите корректную длительность фильма (больше 0 минут).", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtDuration.Focus();
                    return;
                }

                if (!decimal.TryParse(txtRating.Text, out decimal rating) || rating < 0 || rating > 10)
                {
                    MessageBox.Show("Введите корректный рейтинг (0.0 - 10.0).", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtRating.Focus();
                    return;
                }

                // Получаем выбранного режиссера
                Director selectedDirector = null;
                if (cmbDirector.SelectedItem is Director director && director.DirectorId != 0)
                {
                    selectedDirector = director;
                }

                // Получаем выбранные жанры
                var selectedGenres = lstGenres.SelectedItems.Cast<Genre>().ToList();

                // Создаем новый фильм
                var newMovie = new Movie
                {
                    Title = txtTitle.Text.Trim(),
                    ReleaseYear = releaseYear,
                    DurationMinutes = duration,
                    Rating = rating,
                    Description = txtDescription.Text.Trim(),
                    DirectorId = selectedDirector?.DirectorId
                };

                // Добавляем жанры к фильму
                foreach (var genre in selectedGenres)
                {
                    newMovie.Genres.Add(genre);
                }

                // Сохраняем в базу данных
                using (var context = new FilmLibraryBdContext())
                {
                    context.Movies.Add(newMovie);
                    context.SaveChanges();
                }

                MessageBox.Show("Фильм успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении фильма: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Отмена
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}

