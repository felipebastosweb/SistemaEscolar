namespace SistemaEscolar.Site.Client.Models;

public record SerieCadastrar
{
    public Guid SegmentoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int IdadeAdequada { get; set; }
    public DateOnly DataDeNascimentoMinima { get; set; }
}

public record Serie : SerieCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }

    public ICollection<Turma> Turmas { get; set; } = [];
}