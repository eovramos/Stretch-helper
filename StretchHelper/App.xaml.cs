using StretchHelper.Classes;

namespace StretchHelper
{
    public partial class App : Application
    {
        public App(Body body)
        {
            InitializeComponent();
            Task.Run(() => body.LoadAsync()).Wait();
            MainPage = new AppShell();
        }
    }
}
