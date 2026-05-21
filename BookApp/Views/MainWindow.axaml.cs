using Avalonia.Controls;
using BookApp.Models;
using BookApp.ViewModels;

namespace BookApp.Views;

public partial class MainWindow : Window
{
    private MainWindowViewModel? ViewModel => DataContext as MainWindowViewModel;
    
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
    
    private async void OnLoadBooksClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ViewModel != null)
            await ViewModel.LoadBooks();
    }
    
    private async void OnAddBookClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ViewModel != null)
            await ViewModel.AddBook();
    }
    
    private async void OnEditBookClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var button = sender as Button;
        var book = button?.Tag as Book;
        if (ViewModel != null && book != null)
            await ViewModel.EditBook(book);
    }
    
    private async void OnDeleteBookClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var button = sender as Button;
        var book = button?.Tag as Book;
        if (ViewModel != null && book != null)
            await ViewModel.DeleteBook(book);
    }
}