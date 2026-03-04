namespace StretchHelper;

public partial class FeedbackMain : ContentPage
{
	public FeedbackMain()
	{
		InitializeComponent();
	}
    private async void NavToDetailPage(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(FeedbackDetailed));
    }
}