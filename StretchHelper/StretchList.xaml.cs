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

    private async void NavToStretch(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("StretchPerformance");
    }
}