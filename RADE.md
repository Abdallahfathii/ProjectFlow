# ProjectManagementApp — WPF .NET 8
A complete C# .NET 8 WPF desktop application for project management with:
- ✅ Bilingual UI (English / Arabic) with full RTL/LTR switching at runtime
- ✅ MVVM architecture (ViewModelBase + RelayCommand)
- ✅ Authentication (BCrypt.Net-Next) with lockout after 5 failed attempts
- ✅ EF Core 8 + SQLite local database (auto-created in `%AppData%/ProjectManagementApp/app.db`)
- ✅ Touch-friendly UI (48px+ targets, large fonts, ripple-like press feedback)
- ✅ Light/Dark themes via merged ResourceDictionaries
- ✅ TouchKeyboardHelper that launches Windows on-screen keyboard (TabTip.exe)
- ✅ Custom `{loc:Translate Key=...}` markup extension
- ✅ .resx-based localization (Strings.resx, Strings.en.resx, Strings.ar.resx)
## How to build & run
```bash
cd wpf
dotnet restore
dotnet build
dotnet run --project ProjectManagementApp
```
Or open `ProjectManagementApp.sln` in Visual Studio 2022 (17.8+) → F5.
## Default demo login
The app seeds an admin on first launch:
```
Username: admin
Password: demo1234
```
## Project layout
```
ProjectManagementApp/
├── App.xaml / App.xaml.cs           ← startup, DI, culture, theme
├── Views/
│   ├── LoginWindow.xaml(+ .cs)
│   ├── RegisterWindow.xaml(+ .cs)
│   ├── MainWindow.xaml(+ .cs)
│   └── Pages/  (DashboardView, ProjectsView, TasksView, SettingsView, PlaceholderView)
├── ViewModels/                       ← MVVM view-models
├── Models/Models.cs                  ← User, Project, TaskItem, Comment, …
├── Data/AppDbContext.cs              ← EF Core 8 + SQLite
├── Services/                         ← Auth, Localization, Theme, TouchKeyboard
├── Helpers/                          ← Converters, PasswordBoxHelper
├── Resources/                        ← Strings.resx, Strings.en.resx, Strings.ar.resx
└── Themes/Styles.xaml + LightTheme.xaml + DarkTheme.xaml
```
