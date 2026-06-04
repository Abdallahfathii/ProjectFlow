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
public class ProjectsViewModel : ViewModelBase
{
    private readonly AppDbContext _db;
    private readonly SessionService _session;
    public ProjectsViewModel(AppDbContext db, SessionService session)
    {
        _db = db;
        _session = session;
        Reload();
        AddCommand    = new RelayCommand(_ => AddNew());
        SaveCommand   = new RelayCommand(_ => Save(), _ => Editing != null);
        DeleteCommand = new RelayCommand(p => Delete(p as Project));
        EditCommand   = new RelayCommand(p => StartEdit(p as Project));
        CancelCommand = new RelayCommand(_ => Editing = null);
    }
    public ObservableCollection<Project> Projects { get; } = new();
    private Project? _editing;
    public Project? Editing { get => _editing; set => Set(ref _editing, value); }
    public Array AllStatuses   => Enum.GetValues(typeof(ProjectStatus));
    public Array AllPriorities => Enum.GetValues(typeof(Priority));
    public ICommand AddCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand CancelCommand { get; }
    private void Reload()
    {
        Projects.Clear();
        foreach (var p in _db.Projects.OrderByDescending(p => p.CreatedAt))
            Projects.Add(p);
    }
    private void AddNew()
    {
        Editing = new Project
        {
            UserId = _session.CurrentUser?.Id ?? 0,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Status = ProjectStatus.Planning,
            Priority = Priority.Medium
        };
    }
    private void StartEdit(Project? p)
    {
        if (p == null) return;
        Editing = _db.Projects.Find(p.Id);
    }
    private void Save()
    {
        if (Editing == null) return;
        if (string.IsNullOrWhiteSpace(Editing.Name))
        {
            MessageBox.Show(Strings.Get("RequiredField"));
            return;
        }
        if (Editing.Id == 0) _db.Projects.Add(Editing);
        _db.SaveChanges();
        Editing = null;
        Reload();
    }
    private void Delete(Project? p)
    {
        if (p == null) return;
        if (MessageBox.Show(Strings.Get("DeleteConfirm"),
                Strings.Get("Confirm"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var entity = _db.Projects.Find(p.Id);
        if (entity != null) { _db.Projects.Remove(entity); _db.SaveChanges(); Reload(); }
    }
}