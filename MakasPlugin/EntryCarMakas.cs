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
        var me = sender;
        var nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        // crash detection: ani hız kaybı
        float prevSpeed = _service.GetPrevSpeed(me.SessionId);
        float curSpeed = update.Velocity.Length();
        float speedDrop = prevSpeed - curSpeed;
        bool crashDetected = false;
        if (_cfg.CrashResetOnCollision && speedDrop > _cfg.CrashSpeedDropThresholdMetersPerSecond)
        {
            crashDetected = true;
        }
        _service.UpdatePrevSpeed(me.SessionId, curSpeed);

        if (crashDetected)
        {
            var client = me.Client;
            if (client != null)
            {
                _service.ResetPoints(client.Guid, client.Name);
                client.SendChatMessage("[Makas] Kaza algılandı, puanınız sıfırlandı.");
            }
            Log.Information("Makas: Crash detected for {Player}, resetting points", me.Client?.Name);
            return;
        }

        foreach (var other in _service.GetConnectedCarsSnapshot())
        {
            if (other == me) continue;

            // include AI cars if configured
            if (!other.IsConnected && !other.AiControlled) continue; // skip non-connected non-AI

            float prevMe = _service.GetPrevNormalized(me.SessionId) ?? me.Status.NormalizedPosition;
            float prevOther = _service.GetPrevNormalized(other.SessionId) ?? other.Status.NormalizedPosition;
            float curMe = me.Status.NormalizedPosition;
            float curOther = other.Status.NormalizedPosition;

            // world distance
            float distSq = Vector3.DistanceSquared(me.Status.Position, other.Status.Position);
            if (distSq > _cfg.OvertakeDistanceMeters * _cfg.OvertakeDistanceMeters) continue;

            // sıra değişimi kontrolü (basit)
            bool wasBehind = prevMe < prevOther;
            bool nowAhead = curMe > curOther;
            if (wasBehind && nowAhead)
            {
                if (nowMs - _lastMakasTime < _cfg.CooldownSeconds * 1000) continue;

                var client = me.Client;
                if (client != null)
                {
                    _service.AddPoints(client.Guid, client.Name ?? client.SessionId.ToString(), _cfg.PointsPerMakas);
                    // don't broadcast to chat; HUD message sent in AddPoints
                    _lastMakasTime = nowMs;
                    Log.Information("Makas detected: {Player} overtook {Other}", client.Name, other.Client?.Name ?? (other.AiControlled ? "AI" : "Unknown"));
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
