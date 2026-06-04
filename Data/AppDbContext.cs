using Microsoft.EntityFrameworkCore;
using ProjectManagementApp.Models;
namespace ProjectManagementApp.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
    public DbSet<User>        Users        => Set<User>();
    public DbSet<Project>     Projects     => Set<Project>();
    public DbSet<TaskItem>    Tasks        => Set<TaskItem>();
    public DbSet<Category>    Categories   => Set<Category>();
    public DbSet<Comment>     Comments     => Set<Comment>();
    public DbSet<Attachment>  Attachments  => Set<Attachment>();
    public DbSet<UserSetting> UserSettings => Set<UserSetting>();
    public DbSet<AuditLog>    AuditLogs    => Set<AuditLog>();
    public DbSet<Note>        Notes        => Set<Note>();    // ← NEW
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Email).IsUnique();
        b.Entity<User>().HasIndex(u => u.Username).IsUnique();
        b.Entity<Project>()
            .HasOne(p => p.User)
            .WithMany(u => u.Projects)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Entity<TaskItem>()
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Entity<TaskItem>()
            .HasOne(t => t.AssignedUser)
            .WithMany()
            .HasForeignKey(t => t.AssignedUserId)
            .OnDelete(DeleteBehavior.SetNull);
        b.Entity<Comment>()
            .HasOne<TaskItem>()
            .WithMany(t => t.Comments)
            .HasForeignKey(c => c.TaskId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Entity<Attachment>()
            .HasOne<TaskItem>()
            .WithMany(t => t.Attachments)
            .HasForeignKey(a => a.TaskId)
            .OnDelete(DeleteBehavior.Cascade);
        base.OnModelCreating(b);
    }
}