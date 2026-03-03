using StretchHelper.Classes;
using System.Xml;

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

        private async void NavToStretchList(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("StretchList");
        }
    }
}
