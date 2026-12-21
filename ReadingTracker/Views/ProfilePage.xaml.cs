
using ReadingTracker.Services;

namespace ReadingTracker.Views;

public partial class ProfilePage : ContentPage
{
    private readonly ProfilePictureService _profilePictureService;

    public ProfilePage()
    {
        InitializeComponent();
        _profilePictureService = new ProfilePictureService();

        string savedPath = App.CurrentData.ProfilePicturePath;

        // Restore the saved picture without displaying an old status message.
        if (!string.IsNullOrWhiteSpace(savedPath) && File.Exists(savedPath))
        {
            ProfileImage.Source = ImageSource.FromFile(savedPath);
        }

        // Reset the message whenever the page is opened.
        StatusLabel.Text = "Choose or update your profile picture.";
    }

    private async void OnRemovePictureClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Remove Profile Picture",
            "Are you sure you want to remove your personal profile picture?",
            "Yes",
            "No"
        );

        if (!confirm)
            return;

        // Clear the saved picture path.
        App.CurrentData.ProfilePicturePath = string.Empty;

        // Restore the default application image.
        ProfileImage.Source = "dotnet_bot.png";

        // Save the updated profile information.
        await App.SaveCurrentDataAsync();

        StatusLabel.Text = "Your personal profile picture has been removed.";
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
