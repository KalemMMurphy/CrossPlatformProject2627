
using System.Text.Json;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

public class FileStorageService
{
    // Stores the location of the JSON file used to save application data.
    private readonly string _filePath;

    // Configures JSON formatting so the saved file is easier to read.
    private readonly JsonSerializerOptions _jsonOptions =
        new()
        {
            WriteIndented = true
        };

    // Constructor runs when a FileStorageService object is created.
    public FileStorageService()
    {
        // Gets the MAUI application data directory and creates
        // the full path to our reading tracker JSON file.
        _filePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "readingtracker.json"
        );
       
    }

    // Loads the saved application data from the JSON file.
    public async Task<AppData> LoadDataAsync()
    {
        // Check whether the JSON file exists.
        // If it does not exist, this is probably the user's first time
        // opening the application, so return an empty AppData object.
        if (!File.Exists(_filePath))
        {
            return new AppData();
        }

        try
        {
            // Read all the text stored in the JSON file asynchronously.
            string json = await File.ReadAllTextAsync(_filePath);

            // Convert the JSON text back into an AppData object.
            // If deserialisation returns null, create a new AppData object.
            return JsonSerializer.Deserialize<AppData>(
                json,
                _jsonOptions
            ) ?? new AppData();
        }
        catch (JsonException)
        {
            // Handle invalid or damaged JSON without crashing the app.
            return new AppData();
        }
        catch (IOException)
        {
            // Handle file reading errors without crashing the app.
            return new AppData();
        }
    }

    // Saves the current application data into the JSON file.
    public async Task SaveDataAsync(AppData data)
    {
        // Convert the AppData object into formatted JSON text.
        string json = JsonSerializer.Serialize(
            data,
            _jsonOptions
        );

        // Write the JSON text to the application data directory.
        // This is asynchronous so the user interface is not blocked.
        await File.WriteAllTextAsync(_filePath, json);
    }
}
