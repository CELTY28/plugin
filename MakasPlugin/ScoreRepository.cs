using Microsoft.Data.Sqlite;
using Dapper;

namespace MakasPlugin;

public class ScoreRepository
{
    private readonly string _dbPath;
    private readonly string _connString;

    public ScoreRepository(string dbPath)
    {
        _dbPath = dbPath;
        _connString = new SqliteConnectionStringBuilder { DataSource = _dbPath }.ToString();
    }

    public void Initialize()
    {
        using var conn = new SqliteConnection(_connString);
        conn.Execute(@"CREATE TABLE IF NOT EXISTS makas_scores (
            guid INTEGER PRIMARY KEY,
            name TEXT,
            points INTEGER
        )");
    }

    public void AddPoints(ulong guid, string name, int points)
    {
        using var conn = new SqliteConnection(_connString);
        conn.Open();
        var existing = conn.QuerySingleOrDefault<int?>("SELECT points FROM makas_scores WHERE guid = @Guid", new { Guid = (long)guid });
        if (existing == null)
        {
            conn.Execute("INSERT INTO makas_scores(guid, name, points) VALUES(@Guid, @Name, @Points)",
                new { Guid = (long)guid, Name = name, Points = points });
        }
        else
        {
            conn.Execute("UPDATE makas_scores SET points = points + @Points, name = @Name WHERE guid = @Guid",
                new { Points = points, Name = name, Guid = (long)guid });
        }
    }

    public void ResetPoints(ulong guid)
    {
        using var conn = new SqliteConnection(_connString);
        conn.Open();
        conn.Execute("INSERT OR REPLACE INTO makas_scores(guid, name, points) VALUES(@Guid, @Name, 0)",
            new { Guid = (long)guid, Name = "" });
    }

    public int GetPoints(ulong guid)
    {
        using var conn = new SqliteConnection(_connString);
        return conn.QuerySingleOrDefault<int?>("SELECT points FROM makas_scores WHERE guid = @Guid", new { Guid = (long)guid }) ?? 0;
    }

    public IEnumerable<(ulong guid, string name, int points)> GetTop(int count)
    {
        using var conn = new SqliteConnection(_connString);
        return conn.Query<(long guid, string name, int points)>("SELECT guid, name, points FROM makas_scores ORDER BY points DESC LIMIT @Limit", new { Limit = count })
            .Select(r => ((ulong)r.guid, r.name, r.points));
    }
}
