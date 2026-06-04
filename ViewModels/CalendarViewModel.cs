using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using ProjectManagementApp.Data;
using ProjectManagementApp.Helpers;
using ProjectManagementApp.Models;
using ProjectManagementApp.Services;
namespace ProjectManagementApp.ViewModels;
public class CalendarDay
{
    public DateTime? Date { get; set; }
    public bool IsToday { get; set; }
    public bool IsEmpty => Date == null;
    public bool IsCurrentMonth { get; set; } = true;
    public string DayNumber => Date?.Day.ToString() ?? "";
    public List<TaskItem> Tasks { get; set; } = new();
    public bool HasMore => Tasks.Count > 3;
    public int MoreCount => Math.Max(0, Tasks.Count - 3);
    public List<TaskItem> VisibleTasks => Tasks.Take(3).ToList();
}
public class CalendarViewModel : ViewModelBase
{
    private readonly AppDbContext _db;
    private DateTime _cursor;
    public CalendarViewModel(AppDbContext db)
    {
        _db = db;
        _cursor = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        PrevMonthCommand = new RelayCommand(_ => { _cursor = _cursor.AddMonths(-1); Rebuild(); });
        NextMonthCommand = new RelayCommand(_ => { _cursor = _cursor.AddMonths( 1); Rebuild(); });
        TodayCommand     = new RelayCommand(_ => { _cursor = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); Rebuild(); });
        LocalizationManager.Instance.LanguageChanged += (_, _) => Rebuild();
        Rebuild();
    }
    public ObservableCollection<CalendarDay> Days { get; } = new();
    public ObservableCollection<TaskItem>    UpcomingTasks { get; } = new();
    public ObservableCollection<string>      WeekdayHeaders { get; } = new();
    private string _monthLabel = "";
    public string MonthLabel { get => _monthLabel; private set => Set(ref _monthLabel, value); }
    public ICommand PrevMonthCommand { get; }
    public ICommand NextMonthCommand { get; }
    public ICommand TodayCommand { get; }
    private void Rebuild()
    {
        var culture = CultureInfo.CurrentUICulture;
        var tasks = _db.Tasks.ToList();
        Days.Clear();
        var first = _cursor;
        var startDay = (int)first.DayOfWeek; // Sunday = 0
        var daysInMonth = DateTime.DaysInMonth(first.Year, first.Month);
        // Leading blanks
        for (int i = 0; i < startDay; i++)
            Days.Add(new CalendarDay { IsCurrentMonth = false });
        for (int d = 1; d <= daysInMonth; d++)
        {
            var date = new DateTime(first.Year, first.Month, d);
            var dayTasks = tasks.Where(t => t.DueDate.Date == date.Date).ToList();
            Days.Add(new CalendarDay
            {
                Date = date,
                IsToday = date.Date == DateTime.Today,
                Tasks = dayTasks
            });
        }
        // Trailing blanks to fill the row
        while (Days.Count % 7 != 0) Days.Add(new CalendarDay { IsCurrentMonth = false });
        // Headers — culture-aware
        WeekdayHeaders.Clear();
        var baseSun = new DateTime(2024, 6, 2); // a known Sunday
        for (int i = 0; i < 7; i++)
            WeekdayHeaders.Add(baseSun.AddDays(i).ToString("ddd", culture));
        MonthLabel = first.ToString("MMMM yyyy", culture);
        UpcomingTasks.Clear();
        foreach (var t in tasks
                    .Where(x => x.DueDate >= DateTime.Today)
                    .OrderBy(x => x.DueDate)
                    .Take(8))
            UpcomingTasks.Add(t);
    }
}
