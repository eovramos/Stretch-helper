using StretchHelper.Classes;
namespace StretchHelper;

public partial class FeedbackMain : ContentPage
{
    private readonly Body m_body;

	public FeedbackMain(Body body)
	{
		InitializeComponent();
        m_body = body;
	}
    //Load 3 svg's, D/W/M and apply colors for each period
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //Immediately return on revisits
        //NOTE: Maybe store a bool here and check once instead of three calls.
        DailySVG.LoadSVG();
        WeeklySVG.LoadSVG();
        MonthlySVG.LoadSVG();
        //In case they arent loaded yet, OnWebViewNavigated updates colors
        //If they are loaded (revisit), update the colors appropriately
        await DailySVG.ApplyColors(m_body, PointPeriod.Daily);
        await WeeklySVG.ApplyColors(m_body, PointPeriod.Weekly);
        await MonthlySVG.ApplyColors(m_body, PointPeriod.Monthly);
    }

    //TODO: This goes to detail page; however, there is no context for D/W/M.
    //Solution: Add code similar to stretch list to stretch performance 
    // CommandParam
    private async void NavToDetailPage(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(FeedbackDetailed));
    }
}