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
        DailyProgress.Text   = $"{m_body.GetProgressPercent(PointPeriod.Daily)}%";
        WeeklyProgress.Text  = $"{m_body.GetProgressPercent(PointPeriod.Weekly)}%";
        MonthlyProgress.Text = $"{m_body.GetProgressPercent(PointPeriod.Monthly)}%";
    }

    private async void NavToDetailPage(object sender, EventArgs e)
    {
        //Check for sender is the button
        //Get the commandparamter into a string
        //Turn that string into enum -> period
        if (sender is Button button &&
            button.CommandParameter is string periodStr &&
            Enum.TryParse<PointPeriod>(periodStr, out PointPeriod period))
        {
            await Shell.Current.GoToAsync(nameof(FeedbackDetailed),
                new Dictionary<string, object>
                {
                    { nameof(FeedbackDetailed.m_period), period },
                });
        }
    }
}