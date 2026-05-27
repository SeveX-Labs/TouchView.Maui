using Microsoft.Maui.Hosting;
using TouchView.Maui.Handlers;

namespace TouchView.Maui;

public static class AppBuilderExtensions
{
    public static MauiAppBuilder UseTouchViewMaui(this MauiAppBuilder builder)
    {
        builder.ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler<TouchView, TouchViewHandler>();
        });

        return builder;
    }
}
