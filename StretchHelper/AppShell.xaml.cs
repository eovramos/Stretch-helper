namespace StretchHelper
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("StretchList", typeof(StretchList));
            Routing.RegisterRoute("StretchPerformance", typeof(StretchPerformance));
            Routing.RegisterRoute("FeedbackMain", typeof(FeedbackMain));
            Routing.RegisterRoute("FeedbackDetailed", typeof(FeedbackDetailed));
        }
    }
}
