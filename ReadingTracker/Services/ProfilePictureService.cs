using Microsoft.Maui.Storage;
namespace ReadingTracker.Services;
public class ProfilePictureService
{
    // Saves the profile picture to the app's local storage and updates the path in AppData.
    public async Task <string?> PickAndSaveProfilePictureAsync()
    {
      try
        {

            FileResult? selectedFile = await FilePicker.Default.PickAsync(
                   new PickOptions
                   {
                       PickerTitle = "Choose a profile picture",
                       FileTypes = FilePickerFileType.Images
                   });

            // The user cancelled the picker.
            if (selectedFile == null)
            {
                return null;
            }

            // Preserve the selected image's file extension.
            string extension = Path.GetExtension(selectedFile.FileName);

            if (string.IsNullOrWhiteSpace(extension))
            {
                extension = ".jpg";
            }

            // Save the image inside permanent app storage.
            string destinationPath = Path.Combine(
                FileSystem.AppDataDirectory,
                $"profile_picture{extension}");

            using Stream sourceStream = await selectedFile.OpenReadAsync();
            using FileStream destinationStream = File.Create(destinationPath);

            await sourceStream.CopyToAsync(destinationStream);

            return destinationPath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Profile picture error: {ex.Message}");

            throw;
        }
    }
}

