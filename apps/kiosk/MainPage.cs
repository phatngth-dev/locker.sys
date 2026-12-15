using LockSys.Kiosk.ViewModels;
using Microsoft.UI.Xaml.Media;

namespace LockSys.Kiosk;

/// <summary>
/// Kiosk landing page built with C# Markup. The view is declared in code and
/// bound to <see cref="MainViewModel"/>; there is no XAML page file.
/// </summary>
public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.DataContext(new MainViewModel(), (page, vm) => page
            .Background(ThemeResource.Get<Brush>("ApplicationPageBackgroundThemeBrush"))
            .Content(
                new Grid()
                    .Padding(32)
                    .Children(
                        new StackPanel()
                            .HorizontalAlignment(HorizontalAlignment.Center)
                            .VerticalAlignment(VerticalAlignment.Center)
                            .Spacing(12)
                            .Children(
                                new TextBlock()
                                    .Style(ThemeResource.Get<Style>("TitleTextBlockStyle"))
                                    .Text(() => vm.Title),
                                new TextBlock()
                                    .Text(() => vm.Status),
                                new Button()
                                    .HorizontalAlignment(HorizontalAlignment.Center)
                                    .Command(() => vm.RefreshCommand)
                                    .Content("Refresh")))));
    }
}
