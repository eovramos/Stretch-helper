namespace StretchHelper
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("StretchList", typeof(StretchList));
            Routing.RegisterRoute("StretchPerformance", typeof(StretchPerformance));
        }
    }
}
