#if ANDROID
using Android.Content;
using Android.Views;
using Microsoft.Maui.Platform;

namespace TouchView.Maui.Handlers;

public partial class TouchViewHandler
{
    protected override LayoutViewGroup CreatePlatformView()
    {
        return new TouchLayoutViewGroup(Context, this);
    }

    internal bool ShouldConsumeTouches => VirtualView is TouchView { ShouldConsumeTouchEvents: true };

    internal void SendTouchEvent(MotionEvent motionEvent, bool didPanDuringCurrentSequence)
    {
        if (VirtualView is not TouchView touchView || motionEvent.PointerCount == 0)
        {
            return;
        }

        var pointerIndex = Math.Clamp(motionEvent.ActionIndex, 0, motionEvent.PointerCount - 1);
        var density = PlatformView.Context?.Resources?.DisplayMetrics?.Density ?? 1f;
        var x = motionEvent.GetX(pointerIndex) / density;
        var y = motionEvent.GetY(pointerIndex) / density;

        switch (motionEvent.ActionMasked)
        {
            case MotionEventActions.Down:
            case MotionEventActions.PointerDown:
                touchView.SendDown(x, y);
                break;
            case MotionEventActions.Move:
                touchView.SendPanning(x, y);
                break;
            case MotionEventActions.Up:
            case MotionEventActions.PointerUp:
            case MotionEventActions.Cancel:
                touchView.SendUp(x, y);
                if (didPanDuringCurrentSequence)
                {
                    touchView.SendPanned(x, y);
                }

                break;
        }
    }
}

internal sealed class TouchLayoutViewGroup : LayoutViewGroup
{
    private readonly TouchViewHandler handler;
    private bool isTrackingTouchSequence;
    private bool didPanDuringCurrentSequence;

    public TouchLayoutViewGroup(Context context, TouchViewHandler handler)
        : base(context)
    {
        this.handler = handler;
    }

    public override bool DispatchTouchEvent(MotionEvent? motionEvent)
    {
        if (motionEvent is null)
        {
            return base.DispatchTouchEvent(motionEvent);
        }

        var action = motionEvent.ActionMasked;
        switch (action)
        {
            case MotionEventActions.Down:
                isTrackingTouchSequence = true;
                didPanDuringCurrentSequence = false;
                break;
            case MotionEventActions.Move:
                didPanDuringCurrentSequence = true;
                break;
        }

        handler.SendTouchEvent(motionEvent, didPanDuringCurrentSequence);

        if (handler.ShouldConsumeTouches)
        {
            if (action is MotionEventActions.Up or MotionEventActions.Cancel)
            {
                isTrackingTouchSequence = false;
                didPanDuringCurrentSequence = false;
            }

            return true;
        }

        var handledByBase = base.DispatchTouchEvent(motionEvent);
        var handled = handledByBase || isTrackingTouchSequence;

        if (action is MotionEventActions.Up or MotionEventActions.Cancel)
        {
            isTrackingTouchSequence = false;
            didPanDuringCurrentSequence = false;
        }

        return handled;
    }
}
#endif
