using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HabitTracker.Models;

public class Habit : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name { get; }

    private bool _isCompleted;
    public bool IsCompleted
    {
        get => _isCompleted;
        private set
        {
            if (_isCompleted == value) return;
            _isCompleted = value;
            OnPropertyChanged();
        }
    }

    public Habit(string name)
    {
        Name = name;
        _isCompleted = false;
    }

    public void MarkAsCompleted()
    {
        IsCompleted = true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}