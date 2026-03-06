using StretchHelper.Classes;

namespace StretchHelper;

public partial class FeedbackDetailed : ContentPage
{
    private readonly Body m_body;

	public FeedbackDetailed(Body body)
	{
		InitializeComponent();
        m_body = body;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        SVG.LoadSVG();
        await SVG.ApplyColors(m_body, PointPeriod.Daily);
    }
}