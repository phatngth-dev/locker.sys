# LockSys Kiosk

Operator kiosk surface built with Uno Platform 7 (Uno.Sdk 7.0.22), C#, .NET 10, **C# Markup**, and **MVVM**.

- UI is declared in C# with the Uno fluent markup API (`apps/kiosk/MainPage.cs`). There are no XAML page files.
- View models use CommunityToolkit.Mvvm source generators (`[ObservableProperty]`, `[RelayCommand]`) in `apps/kiosk/ViewModels/`.
- `Kiosk.csproj` enables Uno.Sdk features `CSharpMarkup;Mvvm;`, which pull `Uno.WinUI.Markup` and `CommunityToolkit.Mvvm` 8.4.2 as implicit packages.
- WinUI resources load from code in `App.xaml.cs` (`Resources.Build`); the default Fluent 2 Windows controls render the surface.
- The kiosk uses no React, MUI, Fluent UI React, or JavaScript UI framework.

Status: Proposed scaffold. No business feature is implemented. The desktop target (`net10.0-desktop`) is the first kiosk target; additional Uno Platform targets land only when hardware and OS choices are approved.

## Commands

```bash
dotnet build apps/kiosk/Kiosk.csproj -f net10.0-desktop
dotnet run --project apps/kiosk/Kiosk.csproj -f net10.0-desktop
make build-kiosk
make run-kiosk
```

## Structure

| Path | Contents |
|---|---|
| `Kiosk.csproj` | Uno.Sdk single project, `net10.0-desktop`, CSharpMarkup and Mvvm features |
| `App.xaml.cs` | Application entry; builds WinUI resources in code and navigates to `MainPage` |
| `MainPage.cs` | Landing view in C# Markup, bound to `MainViewModel` |
| `ViewModels/MainViewModel.cs` | Landing view model (title, status, refresh command) |
| `Platforms/Desktop/Program.cs` | Desktop host (X11, Linux framebuffer, macOS, Win32) |

## Surface rules

- Calls module CMD and QRY contracts through the platform API only.
- Holds zero direct table, broker, device, or provider access, and zero domain business rules.
- Offline denial follows the fail-closed Proposed default in the lockerhub device requirements.
