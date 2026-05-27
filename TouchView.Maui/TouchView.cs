namespace TouchView.Maui;

public class TouchView : AbsoluteLayout
{
    public event EventHandler<TouchViewEventArgs>? Down;
    public event EventHandler<TouchViewEventArgs>? Up;
    public event EventHandler<TouchViewEventArgs>? Panning;
    public event EventHandler<TouchViewEventArgs>? Panned;

    public bool ShouldConsumeTouchEvents { get; set; }

    internal void SendDown(double x, double y)
    {
        Down?.Invoke(this, new TouchViewEventArgs(x, y));
    }

    internal void SendPanning(double x, double y)
    {
        Panning?.Invoke(this, new TouchViewEventArgs(x, y));
    }

    internal void SendUp(double x, double y)
    {
        Up?.Invoke(this, new TouchViewEventArgs(x, y));
    }

    internal void SendPanned(double x, double y)
    {
        Panned?.Invoke(this, new TouchViewEventArgs(x, y));
    }
}
