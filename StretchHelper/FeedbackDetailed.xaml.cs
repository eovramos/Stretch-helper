using Windows.Graphics.Printing3D;

namespace StretchHelper;

public partial class FeedbackDetailed : ContentPage
{
	public FeedbackDetailed()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SVG.LoadSVG();
    }
}