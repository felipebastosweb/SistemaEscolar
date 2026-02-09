namespace SistemaEscolar.Site.Client.Models;

public record SegmentoCadastrar
{
    public Guid AnoLetivoId { get; set; }
    public string Nome { get; set; } = string.Empty;
}

public record Segmento : SegmentoCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }

    public ICollection<Serie> Series { get; set; } = [];
}