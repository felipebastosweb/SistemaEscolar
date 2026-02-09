namespace SistemaEscolar.Site.Client.Models;

public record AnoLetivoCadastrar
{
    public int Ano { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataDeInicio { get; set; }
    public DateTime? DataDeEncerramento { get; set; }
    public Guid EmpresaId { get; set; }
}

public record AnoLetivo : AnoLetivoCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }

    public ICollection<Segmento> Segmentos { get; set; } = [];
}