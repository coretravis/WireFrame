using Microsoft.Extensions.DependencyInjection;
using WireFrame.UI.Alerts;
using WireFrame.UI.Overlays;

namespace WireFrame.UI.Extensions;

/// <summary>
/// Provides extension methods for registering WireFrame UI services
/// </summary>
public static class WireFrameServiceExtensions
{
    public static IServiceCollection AddWireFrameUI(this IServiceCollection services)
    {

        services.AddSingleton<WfDialogService>();
        services.AddSingleton<WfToastService>();
        return services;
    }
}
