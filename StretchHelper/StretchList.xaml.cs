namespace StretchHelper;

public partial class StretchList : ContentPage
{
	public StretchList()
	{
		InitializeComponent();
	}

    private async void NavToStretch(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("StretchPerformance");
    }
}