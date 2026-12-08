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
        // Load saved application data before displaying the main window.
        CurrentData = _fileStorageService.LoadDataAsync()
            .GetAwaiter()
            .GetResult();

        // Display the main application shell.
        return new Window(new AppShell());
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