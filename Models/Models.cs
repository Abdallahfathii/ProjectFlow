using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace ProjectManagementApp.Models;
public enum ProjectStatus { Planning, InProgress, Completed, OnHold, Cancelled }
public enum TaskItemStatus { ToDo, InProgress, Review, Done }
public enum Priority { Low, Medium, High, Critical }
public enum UserRole { Admin, Manager, Member }
public class User
{
    public int Id { get; set; }
    [Required, MaxLength(150)] public string FullName { get; set; } = "";
    [Required, MaxLength(150)] public string Email { get; set; } = "";
    [Required, MaxLength(80)]  public string Username { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Member;
    public string PreferredLanguage { get; set; } = "en";
    public string PreferredTheme { get; set; } = "Light";
    public string PreferredAccent { get; set; } = "Indigo";           // ← NEW
    public string? ProfilePhotoPath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }
    public bool IsActive { get; set; } = true;
    public int FailedAttempts { get; set; }
    public DateTime? LockUntil { get; set; }
    public List<Project> Projects { get; set; } = new();
}
public class Project
{
    public int Id { get; set; }
    [Required, MaxLength(200)] public string Name { get; set; } = "";
    [MaxLength(200)] public string NameAr { get; set; } = "";
    public string Description { get; set; } = "";
    public string DescriptionAr { get; set; } = "";
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate   { get; set; } = DateTime.Today.AddDays(30);
    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
    public Priority Priority { get; set; } = Priority.Medium;
    public decimal Budget { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<TaskItem> Tasks { get; set; } = new();
}
public class TaskItem
{
    public int Id { get; set; }
    [Required, MaxLength(200)] public string Title { get; set; } = "";
    [MaxLength(200)] public string TitleAr { get; set; } = "";
    public string Description { get; set; } = "";
    public string DescriptionAr { get; set; } = "";
    public TaskItemStatus Status { get; set; } = TaskItemStatus.ToDo;
    public Priority Priority { get; set; } = Priority.Medium;
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public int? AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Comment> Comments { get; set; } = new();
    public List<Attachment> Attachments { get; set; } = new();
}
public class Category
{
    public int Id { get; set; }
    [Required, MaxLength(80)] public string Name { get; set; } = "";
    [MaxLength(80)] public string NameAr { get; set; } = "";
    public string Color { get; set; } = "#6366F1";
    public int UserId { get; set; }
}
public class Comment
{
    public int Id { get; set; }
    [Required] public string Content { get; set; } = "";
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
public class Attachment
{
    public int Id { get; set; }
    [Required] public string FileName { get; set; } = "";
    [Required] public string FilePath { get; set; } = "";
    public int TaskId { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
public class UserSetting
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Theme { get; set; } = "Light";
    public string Language { get; set; } = "en";
    public bool NotificationsEnabled { get; set; } = true;
    public string DateFormat { get; set; } = "yyyy-MM-dd";
}
public class AuditLog
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Action { get; set; } = "";
    public string EntityType { get; set; } = "";
    public string EntityId { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
public class Note
{
    public int Id { get; set; }
    [Required, MaxLength(200)] public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Color { get; set; } = "#FEF3C7";
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
