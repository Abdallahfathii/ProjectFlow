using System;
using System.Diagnostics;
using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace ProjectManagementApp.Data;
/// <summary>
/// Poor-man's schema migrator. EF Core's <c>EnsureCreated()</c> only creates the
/// database the FIRST time — it never adds new columns when the model evolves.
/// This class inspects each table's columns at startup and ALTERs the table to
/// add anything that's missing, so the app keeps working without forcing the
/// user to delete their database every time a new field is added.
/// </summary>
public static class DbMigrator
{
    public static void EnsureSchema(AppDbContext db)
    {
        try
        {
            // ── Users table — columns added in later revisions ──
            EnsureColumn(db, "Users", "PreferredLanguage", "TEXT NOT NULL DEFAULT 'en'");
            EnsureColumn(db, "Users", "PreferredTheme",    "TEXT NOT NULL DEFAULT 'Light'");
            EnsureColumn(db, "Users", "PreferredAccent",   "TEXT NOT NULL DEFAULT 'Indigo'");
            EnsureColumn(db, "Users", "ProfilePhotoPath",  "TEXT NULL");
            EnsureColumn(db, "Users", "FailedAttempts",    "INTEGER NOT NULL DEFAULT 0");
            EnsureColumn(db, "Users", "LockUntil",         "TEXT NULL");
            EnsureColumn(db, "Users", "LastLogin",         "TEXT NULL");
            EnsureColumn(db, "Users", "IsActive",          "INTEGER NOT NULL DEFAULT 1");
        }
        catch (Exception ex)
        {
            Debug.WriteLine("DbMigrator.EnsureSchema failed: " + ex.Message);
        }
    }
    private static void EnsureColumn(AppDbContext db, string table, string column, string definition)
    {
        // SQLite-specific: pragma_table_info returns one row per column.
        var existing = db.Database
            .SqlQuery<string>($"SELECT name AS Value FROM pragma_table_info('{table}')")
            .ToList();
        if (existing.Any(n => string.Equals(n, column, StringComparison.OrdinalIgnoreCase)))
            return;
        try
        {
            db.Database.ExecuteSql($"ALTER TABLE \"{table}\" ADD COLUMN \"{column}\" {definition}");
            Debug.WriteLine($"DbMigrator: added column {table}.{column}");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"DbMigrator: failed to add {table}.{column}: {ex.Message}");
        }
    }
}