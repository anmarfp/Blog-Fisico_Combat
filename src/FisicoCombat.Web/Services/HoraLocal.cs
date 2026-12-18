namespace FisicoCombat.Web.Services;

/// <summary>Converte datas entre UTC e o horário de Brasília, usado em todo o blog.</summary>
public static class HoraLocal
{
    // Id IANA no Linux e no Windows com ICU; id do Windows sem ICU; por fim UTC-3 fixo
    // (o Brasil não tem horário de verão desde 2019).
    private static readonly TimeZoneInfo Brasilia =
        TimeZoneInfo.TryFindSystemTimeZoneById("America/Sao_Paulo", out var iana) ? iana
        : TimeZoneInfo.TryFindSystemTimeZoneById("E. South America Standard Time", out var windows) ? windows
        : TimeZoneInfo.CreateCustomTimeZone("UTC-03", TimeSpan.FromHours(-3), "Brasília (UTC-3)", "Brasília (UTC-3)");

    /// <summary>Momento atual no horário de Brasília.</summary>
    public static DateTime Agora => DeUtc(DateTime.UtcNow);

    /// <summary>Converte uma data gravada em UTC para o horário de Brasília.</summary>
    public static DateTime DeUtc(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Brasilia);

    /// <summary>Converte um horário de Brasília (sem fuso) para UTC.</summary>
    public static DateTime ParaUtc(DateTime local)
    {
        var horario = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        // Evita exceção caso uma data anterior a 2019 caia na hora inexistente do início do horário de verão.
        if (Brasilia.IsInvalidTime(horario)) horario = horario.AddHours(1);
        return TimeZoneInfo.ConvertTimeToUtc(horario, Brasilia);
    }
}
