using System.Collections.Concurrent;
using System.Numerics;
using AssettoServer.Server;
using AssettoServer.Server.Configuration;
using AssettoServer.Shared.Network.Packets.Incoming;
using Microsoft.Data.Sqlite;
using Dapper;
using Serilog;

namespace MakasPlugin;

public class MakasService
{
    private readonly EntryCarManager _entryCarManager;
    private readonly ACServerConfiguration _serverConfiguration;
    private readonly MakasConfiguration _configuration;
    private readonly ScoreRepository _repo;
    private readonly ConcurrentDictionary<byte, EntryCarMakas> _instances = new();

    // geçici: her araç için önceki normalized position
    private readonly ConcurrentDictionary<byte, float> _prevNormalized = new();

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
    }

    private void AddEntry(ACTcpClient client)
    {
        var car = client.EntryCar;
        if (car == null) return;
        var wrapper = new EntryCarMakas(car, this, _configuration);
        _instances[car.SessionId] = wrapper;
        _prevNormalized[car.SessionId] = car.Status.NormalizedPosition;
    }

    private void RemoveEntry(ACTcpClient client)
    {
        var car = client.EntryCar;
        if (car == null) return;
        _instances.TryRemove(car.SessionId, out var _);
        _prevNormalized.TryRemove(car.SessionId, out var _);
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
        Log.Information("Makas: {Name} ({Guid}) +{Points} -> total {Total}", name, guid, points, _repo.GetPoints(guid));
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

    public IEnumerable<EntryCar> GetConnectedCarsSnapshot()
    {
        return _entryCarManager.ConnectedCars.Values.ToArray();
    }
}
