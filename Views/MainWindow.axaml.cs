using Avalonia.Controls;
using Avalonia.Interactivity;
using HabitTracker.ViewModels;

namespace HabitTracker.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(); // <-- ВОТ ЭТО НУЖНО
    }

    private void Add_Click(object? sender, RoutedEventArgs e)
        => (DataContext as MainWindowViewModel)?.AddHabit();

    private void Done_Click(object? sender, RoutedEventArgs e)
        => (DataContext as MainWindowViewModel)?.MarkHabitAsCompleted();

    private void Delete_Click(object? sender, RoutedEventArgs e)
        => (DataContext as MainWindowViewModel)?.RemoveHabit();
}