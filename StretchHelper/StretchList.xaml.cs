using StretchHelper.Classes;
namespace StretchHelper;

public partial class StretchList : ContentPage
{
    private readonly Body m_body;

	public StretchList(Body body)
	{
		InitializeComponent();
        m_body = body;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ModelBubble.LoadSVG();
        await ModelBubble.ApplyColors(m_body, PointPeriod.Daily);
    }
    private async void NavToStretch(object sender, EventArgs e)
    {
        //Check and cast sender, check and store parameter
        if (sender is Button button &&
            button.CommandParameter is StretchNavData navData)
        {
            await Shell.Current.GoToAsync( nameof(StretchPerformance),
                new Dictionary<string, object>
                {
                    { nameof(StretchPerformance.muscleGroupName), navData.muscleGroupName },
                    { nameof(StretchPerformance.isLeftRight), navData.isLeftRight }
                });
        }
    }
}