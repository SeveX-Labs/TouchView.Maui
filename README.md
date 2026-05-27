# TouchView.Maui

TouchView.Maui is a .NET MAUI library for receiving raw touch events on a MAUI layout.

## Features

- `TouchView` inherits from `AbsoluteLayout`.
- Raw touch events: `Down`, `Up`, `Panning`, and `Panned`.
- Touch coordinates through `X`, `Y`, and `Position`.
- Android and iOS support.
- `ShouldConsumeTouchEvents` controls whether the touch sequence can be consumed by `TouchView`.
- Registration through `builder.UseTouchViewMaui()`.
- Sample app included.

## Setup

Register the handler in `MauiProgram.cs`:

```csharp
using TouchView.Maui;

builder
    .UseMauiApp<App>()
    .UseTouchViewMaui();
```

## XAML Example

```xml
<ContentPage
    x:Class="YourApp.MainPage"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:touch="clr-namespace:TouchView.Maui;assembly=TouchView.Maui">

    <touch:TouchView
        Down="OnTouchDown"
        Panning="OnTouchPanning"
        Up="OnTouchUp"
        Panned="OnTouchPanned"
        ShouldConsumeTouchEvents="False">
        <!-- Child views go here -->
    </touch:TouchView>

</ContentPage>
```

## Code-Behind Example

```csharp
private void OnTouchDown(object? sender, TouchViewEventArgs e)
{
    var x = e.X;
    var y = e.Y;
    var position = e.Position;

    Console.WriteLine($"Down at X: {x}, Y: {y}, Position: {position}");
}
```

## Events

- `Down`: first contact.
- `Panning`: touch movement.
- `Up`: release or cancellation.
- `Panned`: end of the pan, raised only if movement happened.

## ShouldConsumeTouchEvents

`ShouldConsumeTouchEvents` controls how `TouchView` participates in the touch sequence:

- `false`: `TouchView` still observes the whole touch sequence where supported, but it does not intentionally block child controls from receiving input.
- `true`: `TouchView` observes events and can consume/block the gesture.

On empty Android areas, the library keeps the touch sequence alive so it can continue receiving `Move` and `Up` events.

## Sample App

The sample app is in `SAMPLE/TouchView.Maui.Sample`.

It shows:

- Live coordinates.
- Last received event.
- Event log.
- Consume switch.
- Child button inside `TouchView`.

## Build

```bash
dotnet restore TouchView.Maui.sln
dotnet build TouchView.Maui/TouchView.Maui.csproj -f net10.0-android
dotnet build TouchView.Maui/TouchView.Maui.csproj -f net10.0-ios
```

## Test

For a MAUI multi-target solution, avoid running:

```bash
dotnet test
```

It can build Android, iOS, and the MAUI sample app too.

There is no `TouchView.Maui.Tests/TouchView.Maui.Tests.csproj` project in the current solution. If a focused test project is added, prefer running it directly:

```bash
dotnet test TouchView.Maui.Tests/TouchView.Maui.Tests.csproj -f net10.0
```

To build Android separately:

```bash
dotnet build TouchView.Maui/TouchView.Maui.csproj -f net10.0-android
```

## Troubleshooting

### XARDF7024: Directory not empty

If Android build fails under `obj/Debug/net10.0-android/lp`, it is often caused by dirty `obj`/`bin` folders or parallel Android builds.

Try cleaning generated folders and restoring again:

```bash
rm -rf TouchView.Maui/bin TouchView.Maui/obj
rm -rf SAMPLE/TouchView.Maui.Sample/bin SAMPLE/TouchView.Maui.Sample/obj
dotnet restore
```

### XA0033: Java version

This is an Android tooling/environment warning. It is not necessarily an error in the library.

## Requirements

- .NET 10.
- .NET MAUI workload.
- Android or iOS workload for the target you want to build.

## Known Limitations

- Advanced multi-touch is not supported yet.
- Windows is not included in v1.
- A `TouchListView`/`CollectionView` touch wrapper is not included in v1.

## License

MIT
