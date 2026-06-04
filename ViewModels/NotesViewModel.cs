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
public class NotesViewModel : ViewModelBase
{
    private readonly AppDbContext _db;
    private readonly SessionService _session;
    public NotesViewModel(AppDbContext db, SessionService session)
    {
        _db = db;
        _session = session;
        Reload();
        AddCommand    = new RelayCommand(_ => AddNew());
        SaveCommand   = new RelayCommand(_ => Save(),   _ => Editing != null);
        DeleteCommand = new RelayCommand(p => Delete(p as Note));
        EditCommand   = new RelayCommand(p => StartEdit(p as Note));
        CancelCommand = new RelayCommand(_ => Editing = null);
        PickColorCommand = new RelayCommand(p =>
        {
            if (Editing != null && p is string c) { Editing.Color = c; OnPropertyChanged(nameof(Editing)); }
        });
    }
    public ObservableCollection<Note> Notes { get; } = new();
    private Note? _editing;
    public Note? Editing { get => _editing; set => Set(ref _editing, value); }
    /// <summary> Sticky-note palette. </summary>
    public string[] PaletteColors { get; } = new[]
    {
        "#FEF3C7", // yellow
        "#DBEAFE", // blue
        "#DCFCE7", // green
        "#FCE7F3", // pink
        "#FFE4E6", // rose
        "#E0E7FF", // indigo
        "#F1F5F9"  // slate
    };
    public ICommand AddCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand PickColorCommand { get; }
    private void Reload()
    {
        Notes.Clear();
        var uid = _session.CurrentUser?.Id ?? 0;
        foreach (var n in _db.Notes.Where(n => n.UserId == uid).OrderByDescending(n => n.UpdatedAt))
            Notes.Add(n);
    }
    private void AddNew()
    {
        Editing = new Note
        {
            UserId = _session.CurrentUser?.Id ?? 0,
            Color = PaletteColors[0],
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
    private void StartEdit(Note? n)
    {
        if (n == null) return;
        // Edit a tracked copy so changes don't reflect until Save is pressed.
        var fresh = _db.Notes.Find(n.Id);
        if (fresh != null) Editing = fresh;
    }
    private void Save()
    {
        if (Editing == null) return;
        if (string.IsNullOrWhiteSpace(Editing.Title))
        {
            MessageBox.Show(Strings.Get("RequiredField"));
            return;
        }
        Editing.UpdatedAt = DateTime.UtcNow;
        if (Editing.Id == 0) _db.Notes.Add(Editing);
        _db.SaveChanges();
        Editing = null;
        Reload();
    }
    private void Delete(Note? n)
    {
        if (n == null) return;
        if (MessageBox.Show(Strings.Get("DeleteConfirm"),
                Strings.Get("Confirm"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var entity = _db.Notes.Find(n.Id);
        if (entity != null) { _db.Notes.Remove(entity); _db.SaveChanges(); Reload(); }
    }
}