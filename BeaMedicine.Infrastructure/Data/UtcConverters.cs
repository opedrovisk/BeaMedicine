using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BeaMedicine.Infrastructure.Data
{
    /// <summary>
    /// Os valores são gravados em UTC. Ao ler, marca o Kind como Utc para que o JSON
    /// saia com "Z" e o navegador converta para o fuso local corretamente.
    /// </summary>
    public static class UtcConverters
    {
        public static readonly ValueConverter<DateTime, DateTime> Required = new(
            v => v,
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        public static readonly ValueConverter<DateTime?, DateTime?> Optional = new(
            v => v,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);
    }
}
