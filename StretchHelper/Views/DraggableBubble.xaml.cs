namespace StretchHelper.Views;

public partial class DraggableBubble : ContentView
{
    private double m_startX;
    private double m_startY;
    public DraggableBubble()
    {
        InitializeComponent();
    }

    public void LoadSVG()
    { 
        model.LoadSVG(); 
    }

    private void OnBubbleDragged(object sender, PanUpdatedEventArgs args)
    {
        switch (args.StatusType)
        {
            case GestureStatus.Started:
                m_startX = TranslationX;
                m_startY = TranslationY;
                break;
            case GestureStatus.Running:
                TranslationX = m_startX + args.TotalX;
                TranslationY = m_startY + args.TotalY;
                break;
        }
    }
}
