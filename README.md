# ProjectFlow — Project Management Desktop App

ProjectFlow is a Windows desktop project-management application built with **C#**, **WPF**, and **.NET 8**. It provides a workspace for managing projects, tracking tasks, collaborating with team members, keeping notes, and reviewing project activity.

The application includes English/Arabic localization with runtime RTL/LTR switching, a touch-friendly interface, and light/dark themes.

## Features

### Project and task management
- Create, edit, and delete projects.
- Store project descriptions, start and end dates, budgets, status, and priority.
- Create and manage tasks associated with projects.
- Assign tasks to team members.
- Track task workflow across To Do, In Progress, Review, and Done.
- Set task priorities and due dates.

### Team and account management
- User registration and login.
- Role-based user roles: Admin, Manager, and Member.
- BCrypt password hashing.
- Login lockout after repeated failed attempts.
- Account and profile preferences.

### Collaboration and productivity
- Task comments and file attachments supported by the data model.
- Personal notes.
- Calendar view.
- Dashboard for project and task overview.
- Activity/audit log data model.

### Personalization and accessibility
- English and Arabic interface.
- Switch language while the application is running.
- Automatic Left-to-Right / Right-to-Left layout switching.
- Light and dark themes.
- Accent color selection.
- Touch-friendly controls.
- Windows on-screen keyboard integration.

### Password recovery
- SMTP email service for password-reset messages.
- Gmail SMTP configuration is supported through the email service.

> Email delivery requires valid SMTP configuration. Do not store SMTP passwords or other credentials in source control.

## Technology Stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Framework | .NET 8 |
| Desktop UI | WPF, XAML |
| Architecture | MVVM |
| Database | SQLite |
| ORM | Entity Framework Core 8 |
| Dependency Injection | Microsoft.Extensions.DependencyInjection |
| Password hashing | BCrypt.Net-Next |
| Localization | .resx resources and runtime culture switching |
| Installer | Inno Setup |

## Project Structure

```text
ProjectFlow/
├── Data/
│   ├── AppDbContext.cs
│   ├── DbMigrator.cs
│   └── DbInitializer.cs
├── Helpers/              # Commands, converters, and UI helpers
├── Models/               # Users, projects, tasks, notes, comments, etc.
├── Resources/            # English and Arabic localization resources
├── Services/             # Authentication, email, localization, themes, sessions
├── Themes/               # Shared styles and light/dark themes
├── ViewModels/           # MVVM presentation logic
├── Views/
│   └── Pages/            # Dashboard, projects, tasks, calendar, notes, settings, team
├── App.xaml
├── App.xaml.cs
├── ProjectManagmentApp.csproj
├── ProjectManagmentApp.sln
└── ProjectFlow_Setup.iss
```

## Requirements

- Windows 10 or Windows 11.
- .NET 8 SDK.
- Visual Studio 2022 (17.8 or later) with the **.NET desktop development** workload, or the .NET CLI.

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/Abdallahfathii/ProjectFlow.git
cd ProjectFlow
```

### 2. Restore dependencies

```bash
dotnet restore ProjectManagmentApp.sln
```

### 3. Build the application

```bash
dotnet build ProjectManagmentApp.sln
```

### 4. Run the application

```bash
dotnet run --project ProjectManagmentApp.csproj
```

You can also open `ProjectManagmentApp.sln` in Visual Studio 2022 and press **F5**.

## Database

ProjectFlow uses SQLite with Entity Framework Core. On startup, the application creates its data directory and initializes the database.

The database is stored under the current Windows user's roaming AppData directory:

```text
%APPDATA%\ProjectManagementApp\app.db
```

User profile photos are stored in:

```text
%APPDATA%\ProjectManagementApp\photos
```

The startup process ensures the database exists, applies the application's schema setup, and seeds initial data where configured.

**Back up the database regularly.** It contains user accounts and project-management information. Close the application before copying the database file.

## Build a Windows Release

To publish a Windows x64 build:

```bash
dotnet publish ProjectManagmentApp.csproj -c Release -r win-x64 --self-contained false
```

The publish output is generated under the project's `bin/Release` directory.

The repository includes an Inno Setup configuration file:

```text
ProjectFlow_Setup.iss
```

Review its source and output directory settings before compiling the installer on another machine.

## Configuration and Security

- Keep SMTP credentials and other secrets outside source code. Use a secure configuration mechanism or environment-specific settings.
- If an email account credential has ever been committed to the repository, revoke it and generate a replacement before using the email integration.
- Do not commit user databases, private attachments, or personal information.
- Use strong passwords and appropriate roles for each account.
- Back up the SQLite database before installing an update or changing the schema.
- Test the published application and installer on a clean Windows machine.

## العربية

### نبذة عن المشروع

**ProjectFlow** هو تطبيق Desktop لإدارة المشاريع والمهام، تم تطويره باستخدام C# وWPF و.NET 8. يتيح للمستخدمين إنشاء المشاريع ومتابعة المهام وتنظيم فريق العمل وتسجيل الملاحظات ومراجعة تقدم العمل من خلال واجهة واحدة.

يدعم التطبيق اللغتين العربية والإنجليزية، مع تغيير اتجاه الواجهة تلقائياً بين RTL وLTR، بالإضافة إلى الوضع الفاتح والداكن.

### المميزات الرئيسية

- إنشاء المشاريع وتعديلها وحذفها.
- تسجيل وصف المشروع والميزانية وتواريخ البداية والنهاية والحالة والأولوية.
- إنشاء المهام وربطها بالمشاريع.
- إسناد المهام إلى أعضاء الفريق.
- متابعة مراحل المهام: To Do وIn Progress وReview وDone.
- إدارة المستخدمين والأدوار: Admin وManager وMember.
- تسجيل الدخول وحماية كلمات المرور باستخدام BCrypt.
- قفل تسجيل الدخول مؤقتاً بعد محاولات فاشلة متكررة.
- لوحة Dashboard لمتابعة المشاريع والمهام.
- Calendar لتنظيم المواعيد والمهام.
- Notes لتسجيل الملاحظات.
- دعم التعليقات والمرفقات في نموذج البيانات.
- سجل نشاط Audit Log.
- دعم العربية والإنجليزية مع تغيير اتجاه الواجهة مباشرة.
- Light Mode وDark Mode وتغيير لون الواجهة.
- دعم لوحة المفاتيح الافتراضية في Windows.
- خدمة إرسال رسائل استعادة كلمة المرور عبر SMTP عند إعداد بيانات البريد بشكل صحيح.

### التقنيات المستخدمة

- C# و.NET 8
- WPF وXAML
- MVVM Architecture
- SQLite
- Entity Framework Core 8
- Dependency Injection
- BCrypt.Net-Next
- ملفات Resources بصيغة RESX للترجمة
- Inno Setup لإنشاء مثبت Windows

### تشغيل المشروع

1. ثبّت .NET 8 SDK.
2. افتح المشروع باستخدام Visual Studio 2022 مع workload الخاص بـ .NET Desktop Development.
3. أو افتح Terminal داخل مجلد المشروع.
4. نفّذ `dotnet restore ProjectManagmentApp.sln`.
5. نفّذ `dotnet build ProjectManagmentApp.sln`.
6. شغّل التطبيق باستخدام `dotnet run --project ProjectManagmentApp.csproj`.

### قاعدة البيانات

يستخدم التطبيق SQLite، ويتم حفظ قاعدة البيانات في المسار التالي:

`%APPDATA%\ProjectManagementApp\app.db`

ويتم حفظ صور الملفات الشخصية في:

`%APPDATA%\ProjectManagementApp\photos`

يُنصح بعمل نسخة احتياطية دورية من قاعدة البيانات، مع إغلاق البرنامج قبل نسخ الملف أو تحديثه.

---

## License

No repository-level license file was identified when this README was prepared. Unless a license is added, all rights remain with the copyright holder; do not assume the project is open-source or available for reuse.
