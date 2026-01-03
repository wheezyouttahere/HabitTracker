using System.Collections.ObjectModel;
using HabitTracker.Models;

namespace HabitTracker.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private string _newHabitName = string.Empty;
    public string NewHabitName
    {
        get => _newHabitName;
        set => SetProperty(ref _newHabitName, value);
    }

    public ObservableCollection<Habit> Habits { get; } = new();

    private Habit? _selectedHabit;
    public Habit? SelectedHabit
    {
        get => _selectedHabit;
        set => SetProperty(ref _selectedHabit, value);
    }

    public void AddHabit()
    {
        if (string.IsNullOrWhiteSpace(NewHabitName))
            return;

        Habits.Add(new Habit(NewHabitName.Trim()));
        NewHabitName = string.Empty;
    }

    public void RemoveHabit()
    {
        if (SelectedHabit is null)
            return;

        Habits.Remove(SelectedHabit);
    }

    public void MarkHabitAsCompleted()
    {
        if (SelectedHabit is null)
            return;

        SelectedHabit.MarkAsCompleted();
    }
}