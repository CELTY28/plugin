using System.Numerics;
using AssettoServer.Shared.Network.Packets.Incoming;
using AssettoServer.Server;
using Serilog;

namespace MakasPlugin;

public class EntryCarMakas
{
    private readonly EntryCar _entryCar;
    private readonly MakasService _service;
    private readonly MakasConfiguration _cfg;
    private long _lastMakasTime = 0;

    public EntryCarMakas(EntryCar entryCar, MakasService service, MakasConfiguration cfg)
    {
        _entryCar = entryCar;
        _service = service;
        _cfg = cfg;

        _entryCar.PositionUpdateReceived += OnPositionUpdateReceived;
        _entryCar.ResetInvoked += OnReset;
    }

    private void OnResetInvoked(EntryCar _, EventArgs _) { /* ignore */ }

    private void OnPositionUpdateReceived(EntryCar sender, in PositionUpdateIn update)
    {
        // basit heuristic: diğer tüm araçlarla karşılaştır
        var me = sender;
        var nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        foreach (var other in _service.GetConnectedCarsSnapshot())
        {
            if (other == me) continue;
            // sadece bağlanmış ve güncel veriye sahip araçlar
            if (other.Client == null || !other.Client.HasSentFirstUpdate) continue;

            float prevMe = _service.GetPrevNormalized(me.SessionId) ?? me.Status.NormalizedPosition;
            float prevOther = _service.GetPrevNormalized(other.SessionId) ?? other.Status.NormalizedPosition;
            float curMe = me.Status.NormalizedPosition;
            float curOther = other.Status.NormalizedPosition;

            // distance world
            float distSq = Vector3.DistanceSquared(me.Status.Position, other.Status.Position);
            if (distSq > _cfg.OvertakeDistanceMeters * _cfg.OvertakeDistanceMeters) continue;

            // sıra değişimi kontrolü (basit)
            bool wasBehind = prevMe < prevOther;
            bool nowAhead = curMe > curOther;
            if (wasBehind && nowAhead)
            {
                // cooldown kontrolü (aynı oyuncuya çok çabuk tekrar puanlama olmasın)
                if (nowMs - _lastMakasTime < _cfg.CooldownSeconds * 1000) continue;

                // puan verme
                var client = me.Client;
                if (client != null)
                {
                    _service.AddPoints(client.Guid, client.Name ?? client.SessionId.ToString(), _cfg.PointsPerMakas);
                    client.SendChatMessage($"[Makas] +{_cfg.PointsPerMakas} puan! (Toplam: {_service.GetPoints(client.Guid)})");
                    _lastMakasTime = nowMs;
                    Log.Information("Makas detected: {Player} overtook {Other}", client.Name, other.Client?.Name);
                }
            }
        }

        // güncel normal pozisyonu kaydet
        _service.UpdatePrevNormalized(me.SessionId, me.Status.NormalizedPosition);
    }

    private void OnReset(EntryCar _, EventArgs _)
    {
        _lastMakasTime = 0;
    }
}
