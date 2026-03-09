using CommunityToolkit.Maui.Views;

namespace StretchHelper;

public partial class MusclePopup : Popup
{
    public MusclePopup(string muscleName, int percent)
    {
        InitializeComponent();
        PopupMuscleName.Text = muscleName;
        PopupProgress.Text   = $"Progress: {percent}%";
    }

    private async void NavToStretchList(object sender, EventArgs e)
    {
        await CloseAsync();
        await Shell.Current.GoToAsync(nameof(StretchList));
    }
}
