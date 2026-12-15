namespace LockSys.Kiosk.ViewModels;

/// <summary>
/// Kiosk landing view model. Scaffold only: holds display state for the
/// operator landing surface. No business rule lives in the kiosk; domain
/// operations call the platform API through module contracts.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "LockSys Kiosk";

    [ObservableProperty]
    private string _status = "Surface status: scaffold. Uno Platform kiosk surface.";

    [RelayCommand]
    private void Refresh()
    {
        Status = "Surface status: scaffold (refreshed).";
    }
}
