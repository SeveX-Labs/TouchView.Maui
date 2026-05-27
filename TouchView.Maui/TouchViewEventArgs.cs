using Microsoft.Maui.Graphics;

namespace TouchView.Maui;

public sealed class TouchViewEventArgs : EventArgs
{
    public TouchViewEventArgs(double x, double y)
    {
        X = x;
        Y = y;
        Position = new Point(x, y);
    }

    public double X { get; }

    public double Y { get; }

    public Point Position { get; }
}
