using System.Collections.Concurrent;
using System.Numerics;
using AssettoServer.Server;
using AssettoServer.Server.Configuration;
using AssettoServer.Shared.Network.Packets.Incoming;
using System.Text.Json;
using Serilog;

namespace MakasPlugin
{
    public class MakasService
    {
        private readonly EntryCarManager _entryCarManager;
        private readonly ACServerConfiguration _serverConfiguration;
        private readonly MakasConfiguration _configuration;
        private readonly ScoreRepository _repo;
        private readonly ConcurrentDictionary<byte, EntryCarMakas> _instances = new();

        // geçici: her araç için önceki normalized position ve önceki hız
        private readonly ConcurrentDictionary<byte, float> _prevNormalized = new();
        private readonly ConcurrentDictionary<byte, float> _prevSpeed = new();

        public MakasService(EntryCarManager entryCarManager,
            ACServerConfiguration serverConfiguration,
            MakasConfiguration configuration)
        {
            _entryCarManager = entryCarManager;
            _serverConfiguration = serverConfiguration;
            _configuration = configuration;

            // DB dosyası: <BaseFolder>/plugins/MakasPlugin/makas.db
            string pluginDir = Path.Combine(_serverConfiguration.BaseFolder, "plugins", "MakasPlugin");
            Directory.CreateDirectory(pluginDir);
            string dbPath = Path.Combine(pluginDir, configuration.DatabaseFileName);
            _repo = new ScoreRepository(dbPath);
            _repo.Initialize();

            // mevcut bağlı araçlar için örnek oluştur
            foreach (var kv in _entryCarManager.ConnectedCars)
            {
                AddEntry(kv.Value);
            }

            _entryCarManager.ClientConnected += (_, clientArgs) =>
            {
                AddEntry(clientArgs);
            };
            _entryCarManager.ClientDisconnected += (_, clientArgs) =>
            {
                RemoveEntry(clientArgs);
            };

            Log.Information("MakasService initialized. Enabled={Enabled}, ClientHudEnabled={ClientHudEnabled}, RespectServerClientMessagesSetting={RespectServerClientMessagesSetting}",
                _configuration.Enabled, _configuration.ClientHudEnabled, _configuration.RespectServerClientMessagesSetting);
        }

        private void AddEntry(ACTcpClient client)
        {
            var car = client.EntryCar;
            if (car == null) return;
            var wrapper = new EntryCarMakas(car, this, _configuration);
            _instances[car.SessionId] = wrapper;
            _prevNormalized[car.SessionId] = car.Status.NormalizedPosition;
            _prevSpeed[car.SessionId] = car.Status.Velocity.Length();
        }

        private void RemoveEntry(ACTcpClient client)
        {
            var car = client.EntryCar;
            if (car == null) return;
            _instances.TryRemove(car.SessionId, out var _);
            _prevNormalized.TryRemove(car.SessionId, out var _);
            _prevSpeed.TryRemove(car.SessionId, out var _);
        }

        internal IEnumerable<(ulong guid, string name, int points)> GetTop(int count)
        {
            return _repo.GetTop(count);
        }

        internal int GetPoints(ulong guid)
        {
            return _repo.GetPoints(guid);
        }

        internal void AddPoints(ulong guid, string name, int points)
        {
            _repo.AddPoints(guid, name, points);
            var total = _repo.GetPoints(guid);
            Log.Information("Makas: {Name} ({Guid}) +{Points} -> total {Total}", name, guid, points, total);

            // mesaj gönder (sadece HUD için) - önce plugin config, sonra sunucu Extra kontrolü
            if (_configuration.ClientHudEnabled)
            {
                // Eğer Sunucu Extra'da ClientMessages kapalıysa ve RespectServerClientMessagesSetting true ise gönderilmiyor
                bool serverAllows = _serverConfiguration.Extra?.EnableClientMessages ?? false;
                if (!_configuration.RespectServerClientMessagesSetting || serverAllows)
                {
                    var client = _entryCarManager.ConnectedCars.Values.FirstOrDefault(c => c.Client != null && c.Client.Guid == guid)?.Client;
                    if (client != null)
                    {
                        var payload = JsonSerializer.Serialize(new { type = "makas_update", points = points, total = total, timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() });
                        client.SendPacket(new CSPLuaMessage { SessionId = client.SessionId, Payload = payload });
                    }
                }
                else
                {
                    Log.Information("Client HUD suppressed because server Extra.EnableClientMessages is false and RespectServerClientMessagesSetting is true.");
                }
            }
        }

        internal void ResetPoints(ulong guid, string? name = null)
        {
            _repo.ResetPoints(guid);
            var client = _entryCarManager.ConnectedCars.Values.FirstOrDefault(c => c.Client != null && c.Client.Guid == guid)?.Client;
            if (client != null && _configuration.ClientHudEnabled && (!_configuration.RespectServerClientMessagesSetting || (_serverConfiguration.Extra?.EnableClientMessages ?? false)))
            {
                var payload = JsonSerializer.Serialize(new { type = "makas_reset", total = 0 });
                client.SendPacket(new CSPLuaMessage { SessionId = client.SessionId, Payload = payload });
            }
        }

        internal float? GetPrevNormalized(byte sessionId)
        {
            if (_prevNormalized.TryGetValue(sessionId, out var v)) return v;
            return null;
        }

        internal void UpdatePrevNormalized(byte sessionId, float value)
        {
            _prevNormalized[sessionId] = value;
        }

        internal float GetPrevSpeed(byte sessionId)
        {
            if (_prevSpeed.TryGetValue(sessionId, out var v)) return v;
            return 0f;
        }

        internal void UpdatePrevSpeed(byte sessionId, float value)
        {
            _prevSpeed[sessionId] = value;
        }

        public IEnumerable<EntryCar> GetConnectedCarsSnapshot()
        {
            return _entryCarManager.ConnectedCars.Values.ToArray();
        }
    }
}
