namespace StretchHelper;

public partial class FeedbackMain : ContentPage
{
	public FeedbackMain()
	{
		InitializeComponent();
	}
    //Load 3 svg's, D/W/M
    protected override void OnAppearing()
    {
        base.OnAppearing();
        DailySVG.LoadSVG();
        WeeklySVG.LoadSVG();
        MonthlySVG.LoadSVG();
    }
    //TODO: This goes to detail page; however, there is no context for D/W/M.
    //Solution: Add code similar to stretch list.
    private async void NavToDetailPage(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(FeedbackDetailed));
    }
}