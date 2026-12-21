
using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker;

public partial class App : Application
{
    // Provides access to the JSON file storage service.
    private readonly FileStorageService _fileStorageService;

    // Holds the application's loaded data while it is running.
    public static AppData CurrentData { get; private set; } = new();

    public App()
    {
        InitializeComponent();

        // Create the file storage service.
        _fileStorageService = new FileStorageService();
    }

    // Creates the main application window.
    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Display a temporary loading screen while data is loaded.
        var window = new Window(new ContentPage
        {
            Content = new ActivityIndicator
            {
                IsRunning = true,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            }
        });

        // Load saved data asynchronously without blocking the UI.
        _ = LoadDataAndShowAppAsync(window);

        return window;
    }

    // Loads saved data and then displays the main application.
    private async Task LoadDataAndShowAppAsync(Window window)
    {
        // Load the user's saved data from the JSON file.
        CurrentData = await _fileStorageService.LoadDataAsync();
        // Restore the saved application theme.
        // Apply the selected theme throughout the application.
        Application.Current!.UserAppTheme =
            App.CurrentData.Theme switch
            {
                "Dark" => AppTheme.Dark,
                "Light" => AppTheme.Light,
                _ => AppTheme.Unspecified
            };
        // Display the main application shell once loading is complete.
        window.Page = new AppShell();
    }

    // Saves the current application data to the JSON file.
    public static async Task SaveCurrentDataAsync()
    {
        // Create the storage service.
        var storageService = new FileStorageService();

        // Save the current application data.
        await storageService.SaveDataAsync(CurrentData);
    }
}
