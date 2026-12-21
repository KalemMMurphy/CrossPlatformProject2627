
using ReadingTracker.Services;

namespace ReadingTracker.Views;

public partial class ProfilePage : ContentPage
{
    private readonly ProfilePictureService _profilePictureService;

    public ProfilePage()
    {
        InitializeComponent();

        _profilePictureService = new ProfilePictureService();

        // Restore the saved profile picture when the page opens.
        string savedPath = App.CurrentData.ProfilePicturePath;

        if (!string.IsNullOrWhiteSpace(savedPath) &&
            File.Exists(savedPath))
        {
            ProfileImage.Source = ImageSource.FromFile(savedPath);
            StatusLabel.Text = "Your profile picture is saved.";
        }
    }

    private async void OnChoosePictureClicked(
        object? sender,
        EventArgs e)
    {
        try
        {
            string? savedPath =
                await _profilePictureService.PickAndSaveProfilePictureAsync();

            if (savedPath == null)
            {
                return;
            }

            App.CurrentData.ProfilePicturePath = savedPath;

            await App.SaveCurrentDataAsync();

            ProfileImage.Source = ImageSource.FromFile(savedPath);

            StatusLabel.Text = "Profile picture saved successfully.";
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Picture Error",
                "Unable to save the selected picture. Please try again.",
                "OK");
        }
    }
}
