namespace ChurchTimer;

public enum TimerState
{
    Stopped,
    Running,
    Paused
}

public class TimerLogic
{
    public int CurrentTimeInSeconds { get; private set; }
    public int InitialTimeInSeconds { get; private set; }
    public TimerState State { get; private set; } = TimerState.Stopped;

    public event Action? OnTimeChanged;
    public event Action? OnStateChanged;

    public void SetTime(int minutes, int seconds)
    {
        InitialTimeInSeconds = (minutes * 60) + seconds;
        Reset();
    }

    public void Start()
    {
        if (State == TimerState.Stopped || State == TimerState.Paused)
        {
            State = TimerState.Running;
            OnStateChanged?.Invoke();
        }
    }

    public void Pause()
    {
        if (State == TimerState.Running)
        {
            State = TimerState.Paused;
            OnStateChanged?.Invoke();
        }
    }

    public void Reset()
    {
        CurrentTimeInSeconds = InitialTimeInSeconds;
        State = TimerState.Stopped;
        OnTimeChanged?.Invoke();
        OnStateChanged?.Invoke();
    }

    public void Tick()
    {
        if (State == TimerState.Running)
        {
            CurrentTimeInSeconds--;
            OnTimeChanged?.Invoke();
        }
    }

    public string GetFormattedTime()
    {
        int absTime = Math.Abs(CurrentTimeInSeconds);
        int mins = absTime / 60;
        int secs = absTime % 60;
        
        string sign = CurrentTimeInSeconds < 0 ? "-" : "";
        // If it's negative zero (e.g. was 0 then became -1, wait. 
        // Logic: 0 -> "00:00". -1 -> "-00:01". 
        // Requirement says: 00:00 -> -00:01. Correct.
        
        return $"{sign}{mins:D2}:{secs:D2}";
    }
}
