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
using FilmotekaBD;

namespace FilmotekaBD
{
    /// <summary>
    /// Логика взаимодействия для TopMovies.xaml
    /// </summary>
    public partial class TopMovies : Window
    {
        public TopMovies()
        {
            InitializeComponent();
            LoadGenres();
            sliderRating.ValueChanged += SliderRating_ValueChanged;
            LoadTopMovies();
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

                    cmbGenre.ItemsSource = genres;
                    cmbGenre.Items.Insert(0, new Genre { GenreId = 0, Name = "Все жанры" });
                    cmbGenre.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки жанров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обновление значения рейтинга
        private void SliderRating_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            txtRatingValue.Text = sliderRating.Value.ToString("F1");
        }

        // Поиск лучших фильмов
        private void btnSearchTop_Click(object sender, RoutedEventArgs e)
        {
            SearchMovies();
        }

        // Топ-10 всех времен
        private void btnTop10AllTime_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new FilmLibraryBdContext())
                {
                    var movies = context.Movies
                        .Include(m => m.Director) // Убедитесь, что это свойство существует в классе Movie
                        .Include(m => m.Genres)
                        .Where(m => m.Rating >= 8.0m)
                        .OrderByDescending(m => m.Rating)
                        .ThenByDescending(m => m.ReleaseYear)
                        .Take(10)
                        .ToList();

                    dgTopMovies.ItemsSource = movies;
                    txtResultsTitle.Text = $"🏆 ТОП-10 ФИЛЬМОВ ВСЕХ ВРЕМЁН (рейтинг ≥ 8.0):";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки топа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Основной метод поиска
        private void SearchMovies()
        {
            try
            {
                decimal minRating = (decimal)sliderRating.Value;
                int limit = int.Parse((cmbLimit.SelectedItem as ComboBoxItem).Content.ToString());

                // Получаем выбранный жанр
                Genre selectedGenre = null;
                if (cmbGenre.SelectedItem is Genre genre)
                {
                    selectedGenre = genre;
                }

                using (var context = new FilmLibraryBdContext())
                {
                    var query = context.Movies
                        .Include(m => m.Genres)
                        .Where(m => m.Rating >= minRating)
                        .OrderByDescending(m => m.Rating)
                        .ThenByDescending(m => m.ReleaseYear)
                        .AsQueryable();

                    // Фильтр по жанру, если выбран конкретный жанр (не "Все жанры")
                    if (selectedGenre != null && selectedGenre.GenreId != 0)
                    {
                        query = query.Where(m => m.Genres.Any(g => g.GenreId == selectedGenre.GenreId));
                    }

                    var movies = query.Take(limit).ToList();
                    dgTopMovies.ItemsSource = movies;
                    UpdateResultsTitle(movies.Count, selectedGenre, minRating);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Загрузка топ фильмов по умолчанию
        private void LoadTopMovies()
        {
            SearchMovies();
        }

        // Сброс фильтров
        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            cmbGenre.SelectedIndex = 0;
            sliderRating.Value = 7.0;
            cmbLimit.SelectedIndex = 0;
            LoadTopMovies();
        }

        // Обновление заголовка результатов
        private void UpdateResultsTitle(int count, Genre genre, decimal minRating)
        {
            string genreText = "всех жанров";

            if (genre != null && genre.GenreId != 0)
            {
                genreText = $"жанра '{genre.Name}'";
            }

            txtResultsTitle.Text = $"🎬 НАЙДЕНО {count} ФИЛЬМОВ {genreText} (рейтинг ≥ {minRating:F1}):";
        }

        // Показать детали выбранного фильма
        private void btnShowDetails_Click(object sender, RoutedEventArgs e)
        {
            var selectedMovie = dgTopMovies.SelectedItem as Movie;
            if (selectedMovie == null)
            {
                MessageBox.Show("Выберите фильм для просмотра деталей.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string genres = selectedMovie.Genres?.Any() == true
                ? string.Join(", ", selectedMovie.Genres.Select(g => g.Name))
                : "Не указаны";

            string message = $@"🎬 {selectedMovie.Title}

                📅 Год: {selectedMovie.ReleaseYear}
                ⭐ Рейтинг: {selectedMovie.Rating:F1}
                ⏱️ Длительность: {selectedMovie.DurationMinutes} мин.
                🎥 Режиссёр: {selectedMovie.Director?.FullName ?? "Не указан"}
                🏷️ Жанры: {genres}
                📖 Описание:
            {selectedMovie.Description ?? "Описание отсутствует"}";

            MessageBox.Show(message, "Детали фильма", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Закрыть окно
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

