using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartListPro.Application.Interfaces;

namespace SmartListPro.Application.ViewModels;

public partial class ProfileViewModel : BaseViewModel
{
    private readonly IBiometricService _biometricService;

    [ObservableProperty]
    private bool _isBiometricAvailable;

    [ObservableProperty]
    private bool _isBiometricEnabled;

    [ObservableProperty]
    private string _biometricStatus = "Checking...";

    public string AppVersion => "1.0.0";
    public string AppName => "SmartList Pro";
    public string AppDescription => "Your smart grocery shopping companion";

    public ProfileViewModel(IBiometricService biometricService)
    {
        _biometricService = biometricService;
        Title = "Profile";
    }

    [RelayCommand]
    private async Task LoadProfileAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            IsBiometricAvailable = await _biometricService.IsAvailableAsync();
            BiometricStatus = IsBiometricAvailable ? "Available" : "Not available on this device";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task TestBiometricAsync()
    {
        if (!IsBiometricAvailable) return;

        try
        {
            var result = await _biometricService.AuthenticateAsync("Verify your identity");
            BiometricStatus = result ? "Authentication successful!" : "Authentication failed";
        }
        catch (Exception)
        {
            BiometricStatus = "Authentication error";
        }
    }

    partial void OnIsBiometricEnabledChanged(bool value)
    {
        BiometricStatus = value ? "Fingerprint lock enabled" : "Fingerprint lock disabled";
    }
}
