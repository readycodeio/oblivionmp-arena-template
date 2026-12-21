using ArenaMod.Server.ArenaPlugin;
using Microsoft.Extensions.Logging;
using ReadyM.Api.DI;
using ReadyM.SDK.Attributes;

namespace ArenaMod.Server;

// The server mod's entry point.
[ModEntry]
public sealed partial class Mod
{
    private void Register(IDependencyRegistrar services)
    {
        services.RegisterSingleton<Arena>();
        services.RegisterSingleton<ArenaUtils>();
        services.RegisterSingleton<ArenaSaveFileDispatcher>();
    }

    private void Init(IDependencyResolver services)
        => services.Resolve<ILogger>().LogInformation("Arena server mod initialized");
}