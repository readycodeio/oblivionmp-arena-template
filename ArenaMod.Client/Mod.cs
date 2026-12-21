using ArenaMod.Common;
using Microsoft.Extensions.Logging;
using OblivionMP.SDK;
using OblivionMP.SDK.Archetypes.Extensions;
using ReadyM.Api.DI;
using ReadyM.SDK.Attributes;
using OblivionMpCSharpMod.Input;

namespace ArenaMod.Client;

// The mod's entry point.
[ModEntry]
public sealed partial class Mod
{
    public static string MyArea = string.Empty;
    public static bool IsInArena = false;

    // Runs in the scan, before anything resolves: registers the mod's services.
    private void Register(IDependencyRegistrar services) => services.RegisterSingleton<ArenaUtils>();

    // Runs after every registration, before any service starts: resolves what the mod uses and binds its keys.
    private void Init(IDependencyResolver services)
    {
        var players = services.Resolve<IPlayers>();
        var input = services.Resolve<IInput>();
        var logger = services.Resolve<ILogger>();
        var rpc = services.Resolve<RpcHandlers>();
        var deadPlayers = services.Resolve<DetectDeadPlayerSystem>();

        input.RegisterKeyBind(ModifierKeys.Control | ModifierKeys.Shift, Key.P, () =>
        {
            if (players.LocalMainCharacter is { } me)
            {
                deadPlayers.HasAnnounced = false;
                me.ResurrectLocalPlayer();
            }
        });

#if DEBUG
        input.RegisterKeyBind(Key.NUM_TWO, () =>
        {
            if (players.LocalMainCharacter is { } me)
            {
                logger.LogWarning(me.Position.ToString());

                float dx = me.Position.X;
                float dy = me.Position.Y;

                double distance = Math.Sqrt(dx * dx + dy * dy);
                logger.LogError("To middle : {diff}, Current Area: {area}", distance, MyArea);
                if (distance > RArenaCommon.Data.ArenaRadius + RArenaCommon.Data.MercyGiveUpMargin)
                {
                    logger.LogWarning("This would trigger out of bounds MercyGiveUp Function");
                }
            }
        });
        input.RegisterKeyBind(Key.NUM_ONE, () =>
        {
            if (players.LocalMainCharacter is { } me)
            {
                logger.LogInformation("Sending request to heal {who}", "local player");
                rpc.SendDemandHeal();
            }
        });
        input.RegisterKeyBind(Key.NUM_THREE, () =>
        {
            if (players.LocalMainCharacter is { } me)
            {
                logger.LogInformation("Sending request to heal {who}", "all players");
                rpc.SendDemandHealAllPlayers();
            }
        });
        input.RegisterKeyBind(Key.NUM_SEVEN, () =>
        {
            if (players.LocalMainCharacter is { } me)
            {
                logger.LogInformation("Sending request to switch position");
                rpc.SendDemandPositionChange();
            }
        });
#endif
    }
}