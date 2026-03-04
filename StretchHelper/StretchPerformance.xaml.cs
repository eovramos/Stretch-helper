using Microsoft.Maui.Dispatching;
using StretchHelper.Classes;
namespace StretchHelper;

public partial class StretchPerformance : ContentPage, IQueryAttributable
{
	//Setup Timer vairables
	private IDispatcherTimer m_timer;
	private TimeSpan m_elapsedTime;
	private bool m_running;

	//Bilateral stretch support
	private enum StretchPhase { Left, Right, Done }
	private StretchPhase m_phase;

	//Setup body
	private readonly Body m_body;
	public string muscleGroupName { get; private set; } = string.Empty;
	public bool isLeftRight { get; private set; }

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.TryGetValue(nameof(muscleGroupName), out var name))
			muscleGroupName = (string)name;

		if (query.TryGetValue(nameof(isLeftRight), out var leftRight))
			isLeftRight = (bool)leftRight;
	}


    public StretchPerformance(Body body)
	{
		InitializeComponent();
		m_body = body;

		m_running = false;
		m_phase = StretchPhase.Left;

		//TODO: This value will be determined by a setting
        m_elapsedTime = TimeSpan.FromSeconds(10); //Starting at 10 seconds

        IDispatcher dispatcher = Application.Current!.Dispatcher;
		m_timer = dispatcher.CreateTimer();
		m_timer.Interval = TimeSpan.FromSeconds(1);
        m_timer.Tick += TimerClick;
	}

	private void TimerClick(object? sender, EventArgs e)
	{
		m_elapsedTime = m_elapsedTime.Subtract(TimeSpan.FromSeconds(1));
		TimerLabel.Text = m_elapsedTime.ToString(@"mm\:ss");
		if (m_elapsedTime == TimeSpan.Zero)
		{
			HandlePhaseComplete();
		}
	}

	private void HandlePhaseComplete()
	{
		m_timer.Stop();
		m_running = false;
		ResetTimer();

		if (isLeftRight && m_phase == StretchPhase.Left)
		{
			// Transition to Right — wait for user button press
			m_phase = StretchPhase.Right;
			SideLabel.Text = "Right Side";
			StartStopButton.Text = "Start Right Side";
		}
		else
		{
			// Non-bilateral OR right side just finished → complete
			ProgressBar.Fill = new SolidColorBrush(Colors.Green);
			StartStopButton.Text = "Complete!";
			StartStopButton.IsEnabled = false;
			m_body.AddPoints(muscleGroupName, 1);
		}
	}

	private void StartTimer(object sender, EventArgs e)
	{
		//Start Stop the timer.
		if (!m_running)
		{
			if (isLeftRight && m_phase == StretchPhase.Left)
			{
				SideLabel.IsVisible = true;
				SideLabel.Text = "Left Side";
			}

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
