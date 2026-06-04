using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ProjectManagementApp.Data;
using ProjectManagementApp.Helpers;
using ProjectManagementApp.Models;
using ProjectManagementApp.Resources;
using ProjectManagementApp.Services;
namespace ProjectManagementApp.ViewModels;
public class TasksViewModel : ViewModelBase
{
    private readonly AppDbContext _db;
    private readonly SessionService _session;
    public TasksViewModel(AppDbContext db, SessionService session)
    {
        _db = db;
        _session = session;
        Projects = new ObservableCollection<Project>(_db.Projects.ToList());
        Users    = new ObservableCollection<User>(_db.Users.ToList());
        Reload();
        AddCommand     = new RelayCommand(_ => AddNew());
        SaveCommand    = new RelayCommand(_ => Save(), _ => Editing != null);
        DeleteCommand  = new RelayCommand(p => Delete(p as TaskItem));
        EditCommand    = new RelayCommand(p => Editing = _db.Tasks.Find((p as TaskItem)!.Id));
        CancelCommand  = new RelayCommand(_ => Editing = null);
        MoveToCommand  = new RelayCommand(p => MoveTo(p as Tuple<TaskItem, TaskItemStatus>));
    }
    public ObservableCollection<TaskItem> ToDoTasks       { get; } = new();
    public ObservableCollection<TaskItem> InProgressTasks { get; } = new();
    public ObservableCollection<TaskItem> ReviewTasks     { get; } = new();
    public ObservableCollection<TaskItem> DoneTasks       { get; } = new();
    public ObservableCollection<Project> Projects { get; }
    public ObservableCollection<User> Users { get; }
    private TaskItem? _editing;
    public TaskItem? Editing { get => _editing; set => Set(ref _editing, value); }
    public Array AllPriorities => Enum.GetValues(typeof(Priority));
    public Array AllStatuses   => Enum.GetValues(typeof(TaskItemStatus));
    public ICommand AddCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand MoveToCommand { get; }
    private void Reload()
    {
        ToDoTasks.Clear(); InProgressTasks.Clear(); ReviewTasks.Clear(); DoneTasks.Clear();
        foreach (var t in _db.Tasks.OrderBy(t => t.DueDate))
        {
            switch (t.Status)
            {
                case TaskItemStatus.ToDo:       ToDoTasks.Add(t); break;
                case TaskItemStatus.InProgress: InProgressTasks.Add(t); break;
                case TaskItemStatus.Review:     ReviewTasks.Add(t); break;
                case TaskItemStatus.Done:       DoneTasks.Add(t); break;
            }
        }
    }
    private void AddNew()
    {
        Editing = new TaskItem
        {
            ProjectId = Projects.FirstOrDefault()?.Id ?? 0,
            AssignedUserId = _session.CurrentUser?.Id,
            DueDate = DateTime.Today.AddDays(7),
            Status = TaskItemStatus.ToDo,
            Priority = Priority.Medium
        };
    }
    private void Save()
    {
        if (Editing == null) return;
        if (string.IsNullOrWhiteSpace(Editing.Title) || Editing.ProjectId == 0)
        {
            MessageBox.Show(Strings.Get("RequiredField"));
            return;
        }
        if (Editing.Id == 0) _db.Tasks.Add(Editing);
        _db.SaveChanges();
        Editing = null;
        Reload();
    }
    private void Delete(TaskItem? t)
    {
        if (t == null) return;
        if (MessageBox.Show(Strings.Get("DeleteConfirm"),
                Strings.Get("Confirm"),
                MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        var entity = _db.Tasks.Find(t.Id);
        if (entity != null) { _db.Tasks.Remove(entity); _db.SaveChanges(); Reload(); }
    }
    private void MoveTo(Tuple<TaskItem, TaskItemStatus>? arg)
    {
        if (arg == null) return;
        var entity = _db.Tasks.Find(arg.Item1.Id);
        if (entity == null) return;
        entity.Status = arg.Item2;
        _db.SaveChanges();
        Reload();
    }
}