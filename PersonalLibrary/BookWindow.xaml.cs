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
using PersonalLibrary.Models;

namespace PersonalLibrary
{
    /// <summary>
    /// Логика взаимодействия для BookWindow.xaml
    /// </summary>
    public partial class BookWindow : Window
    {
        public Book ResultBook { get; private set; }
        public BookWindow(Book book = null)
        {
            InitializeComponent();
            if (book != null)
            {
                TxtTitle.Text = book.Title;
                TxtAuthor.Text = book.Author;
                TxtYear.Text = book.YearPublished.ToString();
                TxtGenre.Text = book.Genre;
                CmbStatus.Text = book.ReadingStatus;
                ResultBook = book;
            }
            else
            {
                ResultBook = new Book();
                CmbStatus.SelectedIndex = 0;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || string.IsNullOrWhiteSpace(TxtAuthor.Text))
            {
                MessageBox.Show("Поля 'Название' и 'Автор' обязательны для заполнения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TxtYear.Text, out int year))
            {
                MessageBox.Show("Год должен быть числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ResultBook.Title = TxtTitle.Text;
            ResultBook.Author = TxtAuthor.Text;
            ResultBook.YearPublished = year;
            ResultBook.Genre = TxtGenre.Text;
            ResultBook.ReadingStatus = (CmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не начата";

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
