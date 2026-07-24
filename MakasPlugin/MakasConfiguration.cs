using YamlDotNet.Serialization;

namespace MakasPlugin;

public class MakasConfiguration
{
    [YamlMember(Description = "Plugin etkin/kapalı")]
    public bool Enabled { get; init; } = true;

    [YamlMember(Description = "İstemci HUD'u etkinleştir (client-side lua ile) — sunucudaki EnableClientMessages da açık olmalıdır)")]
    public bool ClientHudEnabled { get; init; } = true;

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

    [YamlMember(Description = "AI araçlarını say (true/false)")]
    public bool CountAi { get; init; } = true;

    [YamlMember(Description = "Kaza (ani hız düşüşü) sonrası puan sıfırlansın mı?")]
    public bool CrashResetOnCollision { get; init; } = true;

    [YamlMember(Description = "Kaza için hız düşüşü eşiği (m/s). Default 20)")]
    public float CrashSpeedDropThresholdMetersPerSecond { get; init; } = 20f;

    [YamlMember(Description = "Sunucu tarafındaki Client Messages özelliği kapalıysa HUD mesajları gönderilmeyecek (true önerilir)")]
    public bool RespectServerClientMessagesSetting { get; init; } = true;
}
