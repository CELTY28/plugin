using YamlDotNet.Serialization;

namespace MakasPlugin;

public class MakasConfiguration
{
    [YamlMember(Description = "Puan başına değer")]
    public int PointsPerMakas { get; init; } = 10;

    [YamlMember(Description = "Aynı oyuncuya tekrar puan verilmeden önce beklenen süre (saniye)")]
    public int CooldownSeconds { get; init; } = 30;

    [YamlMember(Description = "Makas algılama için maksimum mesafe (metre)")]
    public float OvertakeDistanceMeters { get; init; } = 4.0f;

    [YamlMember(Description = "Kalıcı veritabanı dosya adı (server base/plugins/MakasPlugin/<db>)")]
    public string DatabaseFileName { get; init; } = "makas.db";

    [YamlMember(Description = "Leaderboard gösterilecek adet")]
    public int LeaderboardSize { get; init; } = 10;
}
