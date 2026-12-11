using HomeNet.Infrastructure.Configuration;
using HomeNet.Infrastructure.Panel;
using Microsoft.Extensions.Options;

namespace HomeNet.Web.Presentation;

/// <summary>Picks a device's icon; knows the router's address so the gateway gets the router icon.</summary>
public sealed class DeviceIcons(IOptions<HomeNetOptions> options)
{
    private readonly string? _routerIp = options.Value.StarlinkRouterAddress.Split(':')[0] is { Length: > 0 } ip ? ip : null;

    public string For(DeviceRow device) => DeviceLook.Icon(device, _routerIp);
}
