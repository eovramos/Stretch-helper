using StretchHelper.Classes;

namespace StretchHelper
{
    public partial class MainPage : ContentPage
    {
        private readonly Body m_body;

        public MainPage(Body body)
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

        private async void NavToStretchList(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(StretchList));
        }
        private async void NavToFeedbackMain(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(FeedbackMain));
        }
        //To be removed later
        private async void ToggleModelColor(object sender, EventArgs e)
        {
            await SVG.ToggleColor();
        }
    } 
}
