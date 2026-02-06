namespace StretchHelper
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void NavToStretchList(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("StretchList");
        }
    }
}
