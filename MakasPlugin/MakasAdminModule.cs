using AssettoServer.Commands;
using Qmmands;
using System.Text.Json;

namespace MakasPlugin;

public class MakasAdminModule : ACModuleBase
{
    private readonly MakasService _makasService;

    public MakasAdminModule(MakasService makasService)
    {
        _makasService = makasService;
    }

    [Command("makastest"), Description("Send a test makas HUD update to yourself or all players. Usage: /makastest [points] [all]")]
    public void MakasTest(int points = 10, string target = "me")
    {
        var client = Context.Client;
        if (target.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var c in Context.Server.EntryCarManager.ConnectedCars.Values)
            {
                var cl = c.Client;
                if (cl == null || !cl.HasSentFirstUpdate) continue;
                var payload = JsonSerializer.Serialize(new { type = "makas_update", points = points, total = _makasService.GetPoints(cl.Guid) + points });
                cl.SendPacket(new CSPLuaMessage { SessionId = cl.SessionId, Payload = payload });
            }
            Reply("Sent test makas HUD to all connected players.");
            return;
        }

        if (client == null)
        {
            Reply("This command must be used in-game.");
            return;
        }

        var payloadMe = JsonSerializer.Serialize(new { type = "makas_update", points = points, total = _makasService.GetPoints(client.Guid) + points });
        client.SendPacket(new CSPLuaMessage { SessionId = client.SessionId, Payload = payloadMe });
        Reply($"Sent test makas HUD to you: +{points} (temporary display)");
    }
}
