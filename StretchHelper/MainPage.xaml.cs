using StretchHelper.Classes;
using System.Xml;

namespace StretchHelper
{
    public partial class MainPage : ContentPage
    {
        private Body m_body;
        public MainPage(Body body)
        {
            InitializeComponent();
            m_body = body;
        }

        private async void NavToStretchList(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("StretchList");
        }
        private async void OnBoxTapped(object sender, EventArgs e)
        {
            //TODO: Will need changed to feedback main upon
            await Shell.Current.GoToAsync(nameof(FeedbackMain));
        }
    }
}
