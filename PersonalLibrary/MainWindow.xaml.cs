using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PersonalLibrary.Models;

namespace PersonalLibrary
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly BookRepository _repository;
        private List<Book> _allBooks;
        public MainWindow()
        {
            InitializeComponent();
            _repository = new BookRepository();
            FilterStatus.SelectedIndex = 0; // Выбрать "Все" по умолчанию
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _allBooks = _repository.GetAllBooks();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}\nПроверьте строку подключения!", "Ошибка БД");
            }
        }

        private void ApplyFilters()
        {
            if (_allBooks == null) return;

            var filtered = _allBooks.AsEnumerable();

            // Фильтр по названию
            if (!string.IsNullOrWhiteSpace(FilterTitle.Text))
                filtered = filtered.Where(b => b.Title.ToLower().Contains(FilterTitle.Text.ToLower()));

            // Фильтр по автору
            if (!string.IsNullOrWhiteSpace(FilterAuthor.Text))
                filtered = filtered.Where(b => b.Author.ToLower().Contains(FilterAuthor.Text.ToLower()));

            // Фильтр по году
            if (!string.IsNullOrWhiteSpace(FilterYear.Text) && int.TryParse(FilterYear.Text, out int year))
                filtered = filtered.Where(b => b.YearPublished == year);

            // Фильтр по статусу
            if (FilterStatus.SelectedItem is ComboBoxItem item && item.Content.ToString() != "Все")
            {
                string status = item.Content.ToString();
                filtered = filtered.Where(b => b.ReadingStatus == status);
            }

            GridBooks.ItemsSource = filtered.ToList();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void BtnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            FilterTitle.Text = "";
            FilterAuthor.Text = "";
            FilterYear.Text = "";
            FilterStatus.SelectedIndex = 0;
            ApplyFilters();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var bookWindow = new BookWindow();
            if (bookWindow.ShowDialog() == true)
            {
                try
                {
                    _repository.AddBook(bookWindow.ResultBook);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (GridBooks.SelectedItem is Book selectedBook)
            {
                var bookWindow = new BookWindow(selectedBook);
                if (bookWindow.ShowDialog() == true)
                {
                    try
                    {
                        _repository.UpdateBook(bookWindow.ResultBook);
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка обновления: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для редактирования.");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GridBooks.SelectedItem is Book selectedBook)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить '{selectedBook.Title}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _repository.DeleteBook(selectedBook.Id);
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для удаления.");
            }
        }
    }
}