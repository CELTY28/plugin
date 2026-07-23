using AssettoServer.Commands;
using Qmmands;

namespace MakasPlugin;

public class MakasCommandModule : ACModuleBase
{
    private readonly MakasService _makas;

    public MakasCommandModule(MakasService makas)
    {
        _makas = makas;
    }

    [Command("makasskor")]
    public void MakasSkor()
    {
        var client = Context.Client;
        if (client == null)
        {
            Reply("Bu komut oyun içinden çalıştırılmalıdır.");
            return;
        }

        int points = _makas.GetPoints(client.Guid);
        Reply($"Sizin makas puanınız: {points}");
    }

    [Command("makasleaderboard")]
    public void MakasLeaderboard()
    {
        var top = _makas.GetTop(10);
        string outMsg = "Makas Leaderboard:\n";
        int i = 1;
        foreach (var (guid, name, points) in top)
        {
            outMsg += $"{i}. {name} — {points}\n";
            i++;
        }
        Reply(outMsg);
    }
}
