
using ReadingTracker.Models;

namespace ReadingTracker.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();

        // Load saved settings into the pickers.
        ThemePicker.SelectedItem = App.CurrentData.Theme;
        SortPicker.SelectedItem = App.CurrentData.LibrarySortPreference;
        StatusPicker.SelectedItem = App.CurrentData.DefaultReadingStatus;
    }

    private async void OnSaveSettingsClicked(
        object? sender,
        EventArgs e)
    {
        if (ThemePicker.SelectedItem == null ||
            SortPicker.SelectedItem == null ||
            StatusPicker.SelectedItem == null)
        {
            await DisplayAlertAsync(
                "Missing Settings",
                "Please select an option for every setting.",
                "OK");

            return;
        }

        // Save selected preferences.
        App.CurrentData.Theme = ThemePicker.SelectedItem.ToString()!;
        App.CurrentData.LibrarySortPreference = SortPicker.SelectedItem.ToString()!;
        App.CurrentData.DefaultReadingStatus = StatusPicker.SelectedItem.ToString()!;

        // Apply the selected application theme immediately.
        Application.Current!.UserAppTheme =
            App.CurrentData.Theme == "Dark"
                ? AppTheme.Dark
                : AppTheme.Light;

        await App.SaveCurrentDataAsync();

        SettingsMessageLabel.Text = "Settings saved successfully.";
    }
}
