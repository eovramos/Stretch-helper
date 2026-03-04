using Microsoft.Maui.Dispatching;
using StretchHelper.Classes;
namespace StretchHelper;

[QueryProperty(nameof(muscleGroupName), "MuscleGroup")]
public partial class StretchPerformance : ContentPage
{
	//Setup Timer vairables
	private IDispatcherTimer m_timer;
	private TimeSpan m_elapsedTime;
	private bool m_running;

	//Setup body
	private readonly Body m_body;
	public string muscleGroupName { get; private set; }
	public bool isLeftRight { get; private set; }
	

    public StretchPerformance(Body body)
	{
		InitializeComponent();
		m_body = body;

		m_running = false;

		//TODO: This value will be determined by a setting
        m_elapsedTime = TimeSpan.FromSeconds(10); //Starting at 10 seconds

        IDispatcher dispatcher = Application.Current.Dispatcher;
		m_timer = dispatcher.CreateTimer();
		m_timer.Interval = TimeSpan.FromSeconds(1);
        m_timer.Tick += TimerClick;
	}

	private void TimerClick(object sender, EventArgs e)
	{
		m_elapsedTime = m_elapsedTime.Subtract(TimeSpan.FromSeconds(1));
		TimerLabel.Text = m_elapsedTime.ToString(@"mm\:ss");
		if (m_elapsedTime == TimeSpan.Zero)
		{
			//Stop the timer
			StartTimer(sender, e);

			ResetTimer();

			//Update colors/points of muscle groups
			ProgressBar.Fill = new SolidColorBrush(Colors.Green);
		}
	}

	private void StartTimer(object sender, EventArgs e)
	{
		//Start Stop the timer.
		if (!m_running)
		{
			m_timer.Start();
			StartStopButton.Text = "Stop Timer";
		}
		if (m_running)
		{
			m_timer.Stop();
			StartStopButton.Text = "Start Timer";
		}
		m_running = !m_running;
	}

	private void ResetTimer()
	{
		//Reset timer
		m_elapsedTime = TimeSpan.FromSeconds(10);
        TimerLabel.Text = m_elapsedTime.ToString(@"mm\:ss");
    }
}