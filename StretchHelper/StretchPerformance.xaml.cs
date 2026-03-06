using Microsoft.Maui.Dispatching;
using StretchHelper.Classes;
using Windows.Graphics.Printing3D;
namespace StretchHelper;

public partial class StretchPerformance : ContentPage, IQueryAttributable
{
	//Setup Timer vairables
	private IDispatcherTimer m_timer;
	private TimeSpan m_elapsedTime;
	private bool m_running;

	//Bilateral stretch support
	private enum StretchPhase { Left, Change, Done }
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

		//NOTE: This value will be determined by a setting later
        m_elapsedTime = TimeSpan.FromSeconds(3); //Starting at 10 seconds
        TimerLabel.Text = m_elapsedTime.ToString(@"mm\:ss");

        IDispatcher dispatcher = Application.Current!.Dispatcher;
		m_timer = dispatcher.CreateTimer();
		m_timer.Interval = TimeSpan.FromSeconds(1);
        m_timer.Tick += TimerClick;
    }

	private void TimerClick(object? sender, EventArgs e)
	{
		m_elapsedTime = m_elapsedTime.Subtract(TimeSpan.FromSeconds(1));
		TimerLabel.Text = m_elapsedTime.ToString(@"mm\:ss");
		if (m_elapsedTime <= TimeSpan.Zero)
		{
			TimerExpired();
		}
	}

	//Async becuase of visual update after stretch is complete.
	private async void TimerExpired()
	{
		m_timer.Stop();
		m_running = false;

		//Check for done
		if (!isLeftRight || m_phase == StretchPhase.Done)
		{
            //User setting handles
            ResetTimer(3);
            // Non-bilateral OR right side just finished → complete
            ProgressBar.BackgroundColor = Color.FromArgb("#2E7D32");
            StartStopButton.Text = "Complete!";
            StartStopButton.IsEnabled = false;
            m_body.AddPoints(muscleGroupName, 1);
            await ModelBubble.ApplyColors(m_body, PointPeriod.Daily);
        }
        else if (m_phase == StretchPhase.Left)
        {
            //Changover time
            ResetTimer(2);
            //Transition to Right — wait for user button press
            StartStopButton.IsEnabled = false;
            SideLabel.Text = "Changing over..";
            StartStopButton.Text = "Changing over..";
            m_phase = StretchPhase.Change;
            m_timer.Start();
            m_running = true;
        }
		else //LR true and not first time through
        {
            //User Setting handles
            ResetTimer(3);
            StartStopButton.IsEnabled = true;
            SideLabel.Text = "Right Side";
            StartStopButton.Text = "Stop Timer";
			m_phase = StretchPhase.Done;
            m_timer.Start();
            m_running = true;
        }
	}
	private void StartStopTimer_Click(object sender, EventArgs e)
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
	private void ResetTimer(int seconds)
	{
		//Reset timer
		m_elapsedTime = TimeSpan.FromSeconds(seconds);
        TimerLabel.Text = m_elapsedTime.ToString(@"mm\:ss");
    }
	protected override async void OnAppearing()
    {
        base.OnAppearing();
		ModelBubble.LoadSVG();
        await ModelBubble.ApplyColors(m_body, PointPeriod.Daily);

        if(isLeftRight)
		{
            SideLabel.IsVisible = true;
            SideLabel.Text = "Left Side";
        }
    }
}

