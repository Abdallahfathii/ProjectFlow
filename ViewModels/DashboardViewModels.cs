using System;
using System.Collections.Generic;
using System.Linq;
using ProjectManagementApp.Data;
using ProjectManagementApp.Helpers;
using ProjectManagementApp.Models;
namespace ProjectManagementApp.ViewModels;
public class DashboardViewModel : ViewModelBase
{
    public DashboardViewModel(AppDbContext db)
    {
        var projects = db.Projects.ToList();
        var tasks    = db.Tasks.ToList();
        var users    = db.Users.ToList();
        TotalProjects = projects.Count;
        ActiveTasks   = tasks.Count(t => t.Status != TaskItemStatus.Done);
        CompletedTasks= tasks.Count(t => t.Status == TaskItemStatus.Done);
        TeamMembers   = users.Count;
        TotalBudget   = projects.Sum(p => p.Budget);
        ProjectsByStatus = projects
            .GroupBy(p => p.Status)
            .Select(g => new StatusBucket { Status = g.Key.ToString(), Count = g.Count() })
            .ToList();
        RecentProjects = projects
            .OrderByDescending(p => p.CreatedAt)
            .Take(5)
            .ToList();
        UpcomingTasks = tasks
            .Where(t => t.Status != TaskItemStatus.Done && t.DueDate >= DateTime.Today.AddDays(-1))
            .OrderBy(t => t.DueDate)
            .Take(6)
            .ToList();
    }
    public int TotalProjects { get; }
    public int ActiveTasks { get; }
    public int CompletedTasks { get; }
    public int TeamMembers { get; }
    public decimal TotalBudget { get; }
    public List<StatusBucket> ProjectsByStatus { get; }
    public List<Project> RecentProjects { get; }
    public List<TaskItem> UpcomingTasks { get; }
}
public class StatusBucket
{
    public string Status { get; set; } = "";
    public int Count { get; set; }
}