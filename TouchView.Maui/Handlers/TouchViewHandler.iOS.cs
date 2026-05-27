#if IOS || MACCATALYST
using Foundation;
using Microsoft.Maui.Platform;
using UIKit;

namespace TouchView.Maui.Handlers;

public partial class TouchViewHandler
{
    protected override LayoutView CreatePlatformView()
    {
        return new TouchLayoutView(this);
    }

    internal bool ShouldConsumeTouches => VirtualView is TouchView { ShouldConsumeTouchEvents: true };

    internal void SendTouchEvent(NSSet touches, Action<TouchView, double, double> send)
    {
        if (VirtualView is not TouchView touchView || touches.AnyObject is not UITouch touch)
        {
            return;
        }

        var location = touch.LocationInView(PlatformView);
        send(touchView, location.X, location.Y);
    }
}

internal sealed class TouchLayoutView : LayoutView
{
    public TouchLayoutView(TouchViewHandler handler)
    {
        MultipleTouchEnabled = true;
        UserInteractionEnabled = true;
        AddGestureRecognizer(new TouchGestureRecognizer(handler));
    }
}

internal sealed class TouchGestureRecognizer : UIGestureRecognizer
{
    private readonly TouchViewHandler handler;
    private bool didPanDuringCurrentSequence;

    public TouchGestureRecognizer(TouchViewHandler handler)
    {
        this.handler = handler;
        CancelsTouchesInView = false;
        DelaysTouchesBegan = false;
        DelaysTouchesEnded = false;
    }

    public override void TouchesBegan(NSSet touches, UIEvent evt)
    {
        didPanDuringCurrentSequence = false;
        CancelsTouchesInView = handler.ShouldConsumeTouches;
        handler.SendTouchEvent(touches, static (touchView, x, y) => touchView.SendDown(x, y));
        State = UIGestureRecognizerState.Began;
    }

    public override void TouchesMoved(NSSet touches, UIEvent evt)
    {
        didPanDuringCurrentSequence = true;
        handler.SendTouchEvent(touches, static (touchView, x, y) => touchView.SendPanning(x, y));
        State = UIGestureRecognizerState.Changed;
    }

    public override void TouchesEnded(NSSet touches, UIEvent evt)
    {
        var didPan = didPanDuringCurrentSequence;
        handler.SendTouchEvent(touches, (touchView, x, y) =>
        {
            touchView.SendUp(x, y);
            if (didPan)
            {
                touchView.SendPanned(x, y);
            }
        });
        didPanDuringCurrentSequence = false;
        State = UIGestureRecognizerState.Ended;
    }

    public override void TouchesCancelled(NSSet touches, UIEvent evt)
    {
        var didPan = didPanDuringCurrentSequence;
        handler.SendTouchEvent(touches, (touchView, x, y) =>
        {
            touchView.SendUp(x, y);
            if (didPan)
            {
                touchView.SendPanned(x, y);
            }
        });
        didPanDuringCurrentSequence = false;
        State = UIGestureRecognizerState.Cancelled;
    }

    public override bool CanPreventGestureRecognizer(UIGestureRecognizer preventedGestureRecognizer)
    {
        return handler.ShouldConsumeTouches;
    }

    public override bool CanBePreventedByGestureRecognizer(UIGestureRecognizer preventingGestureRecognizer)
    {
        return false;
    }
}
#endif
