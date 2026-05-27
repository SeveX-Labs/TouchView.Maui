using System.Collections.ObjectModel;

namespace TouchView.Maui.Sample;

public partial class MainPage : ContentPage
{
    public ObservableCollection<string> LogItems { get; } = [];

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private void OnTouchDown(object? sender, TouchViewEventArgs e)
    {
        UpdateTouchState("Down", e);
    }

    private void OnTouchPanning(object? sender, TouchViewEventArgs e)
    {
        UpdateTouchState("Panning", e);
    }

    private void OnTouchUp(object? sender, TouchViewEventArgs e)
    {
        UpdateTouchState("Up", e);
    }

    private void OnTouchPanned(object? sender, TouchViewEventArgs e)
    {
        UpdateTouchState("Panned", e);
    }

    private void OnConsumeSwitchToggled(object? sender, ToggledEventArgs e)
    {
        TouchSurface.ShouldConsumeTouchEvents = e.Value;
    }

    private void OnInnerButtonClicked(object? sender, EventArgs e)
    {
        AddLog("Inner button clicked");
    }

    private void UpdateTouchState(string eventName, TouchViewEventArgs e)
    {
        CoordinatesLabel.Text = $"X: {e.X:0.0}, Y: {e.Y:0.0}";
        LastEventLabel.Text = $"Last event: {eventName}";
        AddLog($"{eventName} - X: {e.X:0.0}, Y: {e.Y:0.0}");
    }

    private void AddLog(string message)
    {
        LogItems.Insert(0, message);

        while (LogItems.Count > 30)
        {
            LogItems.RemoveAt(LogItems.Count - 1);
        }
    }
}
