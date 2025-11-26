using FilmotekaBD;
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
    /// Логика взаимодействия для MainAppWindow.xaml
    /// </summary>
    public partial class MainAppWindow : Window
    {
        private int currentUserId;
        private string currentUserRole;
        public MainAppWindow(int userId, string userRole)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUserRole = userRole;
            // Настройка интерфейса в зависимости от роли
            if (currentUserRole != "admin")
            {
                // Скрываем кнопки добавления и удаления для обычных пользователей
                HideButtonsForNonAdmin();
            }

            // Загрузка данных при открытии окна
            LoadMovies();
            LoadGenres();
            LoadDirectors();
            LoadActors();
        }

        // Скрыть кнопки для не-администраторов
        private void HideButtonsForNonAdmin()
        {
            foreach (TabItem tab in mainTabControl.Items)
            {
                if (tab.Content is StackPanel mainStackPanel)
                {
                    foreach (var child in mainStackPanel.Children)
                    {
                        if (child is StackPanel horizontalPanel && horizontalPanel.Orientation == Orientation.Horizontal)
                        {
                            foreach (var element in horizontalPanel.Children)
                            {
                                if (element is Button button)
                                {
                                    string content = button.Content?.ToString() ?? "";
                                    if (content.Contains("Добавить") || content.Contains("Удалить") || content.Contains("➕") || content.Contains("🗑️"))
                                    {
                                        button.Visibility = Visibility.Collapsed;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        // ===================== ОЧИСТКА ПОЛЕЙ ПОИСКА =====================

        // Очистка поиска фильмов
        private void btnClearMovieSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearchMovie.Text = "";
            LoadMovies();
            txtSearchMovie.Focus();
        }

        // Очистка поиска жанров
        private void btnClearGenreSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearchGenre.Text = "";
            LoadGenres();
            txtSearchGenre.Focus();
        }

        // Очистка поиска режиссеров
        private void btnClearDirectorSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearchDirector.Text = "";
            LoadDirectors();
            txtSearchDirector.Focus();
        }

        // Очистка поиска актеров
        private void btnClearActorSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearchActor.Text = "";
            LoadActors();
            txtSearchActor.Focus();
        }

        // Открытие окна лучших фильмов
        private void btnTopMovies_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var topMoviesWindow = new TopMovies();
                topMoviesWindow.Owner = this;
                topMoviesWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия окна лучших фильмов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ===================== ФИЛЬМЫ =====================
        private void LoadMovies()
        {
            using (var context = new FilmLibraryBdContext())
            {
                var movies = context.Movies
                    .Include(m => m.Director)
                    .Include(m => m.MovieActors)
                        .ThenInclude(ma => ma.Actor)
                    .ToList();

                dgMovies.ItemsSource = movies;
            }
        }

        private void btnSearchMovie_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearchMovie.Text.Trim();

            using (var context = new FilmLibraryBdContext())
            {
                var movies = context.Movies
                    .Include(m => m.Director)
                    .Include(m => m.MovieActors)
                        .ThenInclude(ma => ma.Actor)
                    .Where(m => m.Title.Contains(search))
                    .ToList();

                dgMovies.ItemsSource = movies;
            }
        }

        private void btnAddMovie_Click(object sender, RoutedEventArgs e)
        {
            var addMovieWindow = new AddMovieWindow();
            var result = addMovieWindow.ShowDialog();

            if (result == true)
            {
                // Обновляем список фильмов после добавления
                LoadMovies();
                MessageBox.Show("Фильм успешно добавлен в базу данных!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDeleteMovie_Click(object sender, RoutedEventArgs e)
        {
            var selectedMovie = dgMovies.SelectedItem as ModelsDB.Movie;
            if (selectedMovie == null)
            {
                MessageBox.Show("Выберите фильм для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить фильм '{selectedMovie.Title}'?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var context = new ModelsDB.FilmLibraryBdContext())
                {
                    context.Movies.Remove(selectedMovie);
                    context.SaveChanges();
                    LoadMovies(); // Обновляем список
                }
            }
        }

        // ===================== ЖАНРЫ =====================
        private void LoadGenres()
        {
            using (var context = new ModelsDB.FilmLibraryBdContext())
            {
                dgGenres.ItemsSource = context.Genres.ToList();
            }
        }

        private void btnSearchGenre_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearchGenre.Text.Trim();

            using (var context = new ModelsDB.FilmLibraryBdContext())
            {
                dgGenres.ItemsSource = context.Genres
                    .Where(g => g.Name.Contains(search))
                    .ToList();
            }
        }

        private void btnAddGenre_Click(object sender, RoutedEventArgs e)
        {
            var addGenreWindow = new AddGenreWindow();
            var result = addGenreWindow.ShowDialog();

            if (result == true)
            {
                // Обновляем список жанров после добавления
                LoadGenres();
                MessageBox.Show("Жанр успешно добавлен в базу данных!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDeleteGenre_Click(object sender, RoutedEventArgs e)
        {
            var selectedGenre = dgGenres.SelectedItem as ModelsDB.Genre;
            if (selectedGenre == null)
            {
                MessageBox.Show("Выберите жанр для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить жанр '{selectedGenre.Name}'?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var context = new ModelsDB.FilmLibraryBdContext())
                {
                    context.Genres.Remove(selectedGenre);
                    context.SaveChanges();
                    LoadGenres(); // Обновляем список
                }
            }
        }

        // ===================== РЕЖИССЁРЫ =====================
        private void LoadDirectors()
        {
            using (var context = new ModelsDB.FilmLibraryBdContext())
            {
                dgDirectors.ItemsSource = context.Directors.ToList();
            }
        }

        private void btnSearchDirector_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearchDirector.Text.Trim();

            using (var context = new ModelsDB.FilmLibraryBdContext())
            {
                dgDirectors.ItemsSource = context.Directors
                    .Where(d => d.FirstName.Contains(search) || d.LastName.Contains(search))
                    .ToList();
            }
        }

        private void btnAddDirector_Click(object sender, RoutedEventArgs e)
        {
            var addDirectorWindow = new AddDirectorWindow();
            var result = addDirectorWindow.ShowDialog();

            if (result == true)
            {
                // Обновляем список режиссеров после добавления
                LoadDirectors();
                MessageBox.Show("Режиссёр успешно добавлен в базу данных!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDeleteDirector_Click(object sender, RoutedEventArgs e)
        {
            var selectedDirector = dgDirectors.SelectedItem as ModelsDB.Director;
            if (selectedDirector == null)
            {
                MessageBox.Show("Выберите режиссёра для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить режиссёра '{selectedDirector.FirstName} {selectedDirector.LastName}'?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var context = new ModelsDB.FilmLibraryBdContext())
                {
                    context.Directors.Remove(selectedDirector);
                    context.SaveChanges();
                    LoadDirectors(); // Обновляем список
                }
            }
        }

        // ===================== АКТЁРЫ =====================
        private void LoadActors()
        {
            using (var context = new ModelsDB.FilmLibraryBdContext())
            {
                dgActors.ItemsSource = context.Actors.ToList();
            }
        }

        private void btnSearchActor_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearchActor.Text.Trim();

            using (var context = new ModelsDB.FilmLibraryBdContext())
            {
                dgActors.ItemsSource = context.Actors
                    .Where(a => a.FirstName.Contains(search) || a.LastName.Contains(search))
                    .ToList();
            }
        }
        private void btnAddActor_Click(object sender, RoutedEventArgs e)
        {
            var addActorWindow = new AddActorWindow();
            var result = addActorWindow.ShowDialog();

            if (result == true)
            {
                // Обновляем список актеров после добавления
                LoadActors();
                MessageBox.Show("Актёр успешно добавлен в базу данных!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Поиск фильмов по актерам
        private void btnSearchByActors_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string searchText = txtSearchMovie.Text.Trim();

                if (string.IsNullOrEmpty(searchText))
                {
                    MessageBox.Show("Введите имя актера для поиска.", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    txtSearchMovie.Focus();
                    return;
                }

                using (var context = new FilmLibraryBdContext())
                {
                    var movies = context.Movies
                        .Include(m => m.Director)
                        .Include(m => m.MovieActors)
                            .ThenInclude(ma => ma.Actor)
                        .Where(m => m.MovieActors.Any(ma =>
                            ma.Actor.FirstName.Contains(searchText) ||
                            ma.Actor.LastName.Contains(searchText) ||
                            (ma.Actor.FirstName + " " + ma.Actor.LastName).Contains(searchText)))
                        .ToList();

                    dgMovies.ItemsSource = movies;

                    if (movies.Any())
                    {
                        MessageBox.Show($"Найдено {movies.Count} фильмов с участием актера: {searchText}",
                            "Результаты поиска", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Фильмы с участием актера '{searchText}' не найдены.",
                            "Результаты поиска", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске по актерам: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeleteActor_Click(object sender, RoutedEventArgs e)
        {
            var selectedActor = dgActors.SelectedItem as ModelsDB.Actor;
            if (selectedActor == null)
            {
                MessageBox.Show("Выберите актёра для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить актёра '{selectedActor.FirstName} {selectedActor.LastName}'?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var context = new ModelsDB.FilmLibraryBdContext())
                {
                    context.Actors.Remove(selectedActor);
                    context.SaveChanges();
                    LoadActors(); // Обновляем список
                }
            }
        }

        // ===================== ОБЩИЕ =====================
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}

