using BookApp.Models;
using BookApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace BookApp.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _db = new();
    
    public event PropertyChangedEventHandler? PropertyChanged;
    
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    
    private ObservableCollection<Book> _books = new();
    public ObservableCollection<Book> Books
    {
        get => _books;
        set { _books = value; OnPropertyChanged(); }
    }
    
    private string _newTitle = "";
    public string NewTitle
    {
        get => _newTitle;
        set { _newTitle = value; OnPropertyChanged(); }
    }
    
    private string _newAuthor = "";
    public string NewAuthor
    {
        get => _newAuthor;
        set { _newAuthor = value; OnPropertyChanged(); }
    }
    
    private int _newYear = 2024;
    public int NewYear
    {
        get => _newYear;
        set { _newYear = value; OnPropertyChanged(); }
    }
    
    private decimal _newRating = 5;
    public decimal NewRating
    {
        get => _newRating;
        set { _newRating = value; OnPropertyChanged(); }
    }
    
    private string _status = "Готов";
    public string Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }
    
    // Методы
    public async Task LoadBooks()
    {
        Status = "Загрузка...";
        var books = await _db.GetBooksAsync();
        Books.Clear();
        foreach (var book in books)
        {
            Books.Add(book);
        }
        Status = $"Загружено книг: {Books.Count}";
    }
    
    public async Task AddBook()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            Status = "Ошибка: Введите название";
            return;
        }
        
        if (string.IsNullOrWhiteSpace(NewAuthor))
        {
            Status = "Ошибка: Введите автора";
            return;
        }
        
        var book = new Book
        {
            Title = NewTitle,
            Author = NewAuthor,
            Year = NewYear,
            Rating = NewRating
        };
        
        await _db.AddBookAsync(book);
        Status = "Книга добавлена";
        
        NewTitle = "";
        NewAuthor = "";
        NewYear = 2024;
        NewRating = 5;
        
        await LoadBooks();
    }
    
    public async Task EditBook(Book book)
    {
        // Запрашиваем новые значения через простой диалог
        var newTitle = await ShowInputDialog("Редактирование", "Новое название:", book.Title);
        if (string.IsNullOrWhiteSpace(newTitle)) return;
        
        var newAuthor = await ShowInputDialog("Редактирование", "Новый автор:", book.Author);
        if (string.IsNullOrWhiteSpace(newAuthor)) return;
        
        var newYearStr = await ShowInputDialog("Редактирование", "Новый год:", book.Year.ToString());
        if (!int.TryParse(newYearStr, out int newYear)) return;
        
        var newRatingStr = await ShowInputDialog("Редактирование", "Новый рейтинг (0-10):", book.Rating.ToString());
        if (!decimal.TryParse(newRatingStr, out decimal newRating)) return;
        
        book.Title = newTitle;
        book.Author = newAuthor;
        book.Year = newYear;
        book.Rating = newRating;
        
        await _db.UpdateBookAsync(book);
        Status = "Книга обновлена";
        await LoadBooks();
    }
    
    public async Task DeleteBook(Book book)
    {
        await _db.DeleteBookAsync(book.Id);
        Status = "Книга удалена";
        await LoadBooks();
    }
    
    // Простой диалог для ввода (временное решение)
    private Task<string> ShowInputDialog(string title, string message, string defaultValue)
    {
        var tcs = new TaskCompletionSource<string>();
        
        var window = new Avalonia.Controls.Window
        {
            Title = title,
            Width = 400,
            Height = 200,
            WindowStartupLocation = Avalonia.Controls.WindowStartupLocation.CenterOwner
        };
        
        var stackPanel = new Avalonia.Controls.StackPanel { Margin = new Avalonia.Thickness(10) };
        
        stackPanel.Children.Add(new Avalonia.Controls.TextBlock { Text = message, Margin = new Avalonia.Thickness(0, 0, 0, 10) });
        
        var textBox = new Avalonia.Controls.TextBox { Text = defaultValue, Margin = new Avalonia.Thickness(0, 0, 0, 10) };
        stackPanel.Children.Add(textBox);
        
        var buttonPanel = new Avalonia.Controls.StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 10 };
        
        var okButton = new Avalonia.Controls.Button { Content = "OK", Width = 80 };
        okButton.Click += (s, e) =>
        {
            tcs.SetResult(textBox.Text ?? "");
            window.Close();
        };
        
        var cancelButton = new Avalonia.Controls.Button { Content = "Отмена", Width = 80 };
        cancelButton.Click += (s, e) =>
        {
            tcs.SetResult("");
            window.Close();
        };
        
        buttonPanel.Children.Add(okButton);
        buttonPanel.Children.Add(cancelButton);
        stackPanel.Children.Add(buttonPanel);
        
        window.Content = stackPanel;
        window.ShowDialog(App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop ? desktop.MainWindow : null);
        
        return tcs.Task;
    }
}