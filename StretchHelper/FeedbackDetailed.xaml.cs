using CommunityToolkit.Maui.Views;
using StretchHelper.Classes;

namespace StretchHelper;

public partial class FeedbackDetailed : ContentPage, IQueryAttributable
{
    private readonly Body m_body;
    public PointPeriod m_period { get; private set; }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(nameof(m_period), out var period))
            m_period = (PointPeriod)period;
    }

    public FeedbackDetailed(Body body)
    {
        InitializeComponent();
        m_body = body;
        SVG.MuscleGroupTapped += OnMuscleGroupTapped;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        SVG.LoadSVG();
        await SVG.ApplyColors(m_body, m_period);
        await SVG.EnableMuscleGroupTapping();
        Progress.Text = $"Progress: {m_body.GetProgressPercent(m_period)}%";
    }

    private async void OnMuscleGroupTapped(string muscleName)
    {
        int percent = m_body.GetMusclePercent(muscleName, m_period);
        await this.ShowPopupAsync(new MusclePopup(muscleName, percent));
    }
}