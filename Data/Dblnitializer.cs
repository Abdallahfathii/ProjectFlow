using System;
using System.Linq;
using ProjectManagementApp.Models;
namespace ProjectManagementApp.Data;
public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any()) return;
        var admin = new User
        {
            FullName = "Demo Admin",
            Email = "admin@demo.com",
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo1234"),
            Role = UserRole.Admin,
            PreferredLanguage = "en",
            PreferredTheme = "Light"
        };
        var sara = new User
        {
            FullName = "Sara Ahmed",
            Email = "sara@demo.com",
            Username = "sara",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo1234"),
            Role = UserRole.Manager,
            PreferredLanguage = "ar"
        };
        var omar = new User
        {
            FullName = "Omar Khalid",
            Email = "omar@demo.com",
            Username = "omar",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo1234"),
            Role = UserRole.Member
        };
        db.Users.AddRange(admin, sara, omar);
        db.SaveChanges();
        var p1 = new Project
        {
            Name = "Website Redesign", NameAr = "إعادة تصميم الموقع",
            Description = "Modernize the marketing website.", DescriptionAr = "تحديث الموقع التسويقي.",
            StartDate = DateTime.Today.AddDays(-10), EndDate = DateTime.Today.AddDays(25),
            Status = ProjectStatus.InProgress, Priority = Priority.High, Budget = 28000m,
            UserId = admin.Id
        };
        var p2 = new Project
        {
            Name = "Mobile App MVP", NameAr = "تطبيق الجوال MVP",
            Description = "Build the iOS/Android MVP.", DescriptionAr = "بناء النسخة الأولية للهاتف.",
            StartDate = DateTime.Today.AddDays(-5), EndDate = DateTime.Today.AddDays(60),
            Status = ProjectStatus.Planning, Priority = Priority.Critical, Budget = 75000m,
            UserId = admin.Id
        };
        var p3 = new Project
        {
            Name = "Marketing Campaign Q4", NameAr = "حملة تسويقية للربع الرابع",
            Description = "Launch the holiday campaign.", DescriptionAr = "إطلاق حملة الأعياد.",
            StartDate = DateTime.Today.AddDays(-30), EndDate = DateTime.Today.AddDays(-2),
            Status = ProjectStatus.Completed, Priority = Priority.Medium, Budget = 12000m,
            UserId = admin.Id
        };
        db.Projects.AddRange(p1, p2, p3);
        db.SaveChanges();
        db.Tasks.AddRange(
            new TaskItem { Title = "Define brand palette",   TitleAr = "تحديد لوحة الألوان",       Status = TaskItemStatus.Done,       Priority = Priority.Medium,   DueDate = DateTime.Today.AddDays(-7), ProjectId = p1.Id, AssignedUserId = sara.Id },
            new TaskItem { Title = "Wireframe homepage",     TitleAr = "تصميم هيكلي للصفحة",      Status = TaskItemStatus.Done,       Priority = Priority.High,     DueDate = DateTime.Today.AddDays(-3), ProjectId = p1.Id, AssignedUserId = sara.Id },
            new TaskItem { Title = "Implement hero section", TitleAr = "تنفيذ القسم الرئيسي",      Status = TaskItemStatus.InProgress, Priority = Priority.High,     DueDate = DateTime.Today.AddDays( 2), ProjectId = p1.Id, AssignedUserId = omar.Id },
            new TaskItem { Title = "Setup CMS",              TitleAr = "إعداد نظام إدارة المحتوى", Status = TaskItemStatus.Review,     Priority = Priority.Medium,   DueDate = DateTime.Today.AddDays( 4), ProjectId = p1.Id, AssignedUserId = admin.Id },
            new TaskItem { Title = "User research",          TitleAr = "بحث المستخدمين",           Status = TaskItemStatus.ToDo,       Priority = Priority.High,     DueDate = DateTime.Today.AddDays( 6), ProjectId = p2.Id, AssignedUserId = sara.Id },
            new TaskItem { Title = "Feature spec doc",       TitleAr = "وثيقة المواصفات",          Status = TaskItemStatus.ToDo,       Priority = Priority.Critical, DueDate = DateTime.Today.AddDays( 9), ProjectId = p2.Id, AssignedUserId = admin.Id },
            new TaskItem { Title = "Holiday banner ads",     TitleAr = "إعلانات الأعياد",          Status = TaskItemStatus.Done,       Priority = Priority.Medium,   DueDate = DateTime.Today.AddDays(-5), ProjectId = p3.Id, AssignedUserId = sara.Id }
        );
        // ───────── Sample notes ─────────
        db.Notes.AddRange(
            new Note { Title = "Sprint planning ideas", Content = "Discuss roadmap for next quarter.\nReview backlog priorities.", Color = "#FEF3C7", UserId = admin.Id },
            new Note { Title = "Meeting with design",   Content = "Confirm new color palette and typography decisions.",            Color = "#DBEAFE", UserId = admin.Id },
            new Note { Title = "Bug — login crash",     Content = "Repro on Win10 only. Investigate WPF Stylus bindings.",          Color = "#FCE7F3", UserId = admin.Id }
        );
        db.SaveChanges();
    }
}