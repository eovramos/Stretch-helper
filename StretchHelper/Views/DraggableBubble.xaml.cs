using StretchHelper.Classes;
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

    //Pass Through method for when the bubble is rendered and colors are being applied.
    //TODO: Add Body references and injection
    public async Task ApplyColors(Body body, PointPeriod period)
    {
        await model.ApplyColors(body, period);
    }

    private void OnBubbleDragged(object sender, PanUpdatedEventArgs args)
    {
        //Based on the bubble moving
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
            case GestureStatus.Completed:
                SnapToEdge();
                break;
        }
    }

    //Needs async as the "snap back" action needs to complete
    private async void SnapToEdge()
    {
        //This refers to contentview of encompasing xaml
        double screenWidth = this.Width;
        double bubbleWidth = Bubble.Width;
        double middle = screenWidth / 2;
        double bubbleCenter = TranslationX + bubbleWidth / 2;

        if (bubbleCenter < middle)
        {
            // Snap left
            await this.TranslateTo(0, TranslationY, 200);
        }
        else
        {
            // Snap right
            await this.TranslateTo(screenWidth - bubbleWidth, TranslationY, 200);
        }
    }

    private async void OnBubbleDoubleTapped(object sender, EventArgs args)
    {
        //Absolute route so hitting back doesn't take you to random stretching screens.
        await Shell.Current.GoToAsync($"//MainPage/{nameof(FeedbackMain)}");
    }
}
