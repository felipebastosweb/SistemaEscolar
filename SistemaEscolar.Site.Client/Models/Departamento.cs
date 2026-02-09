namespace SistemaEscolar.Site.Client.Models;

public record DepartamentoCadastrar
{
    public Guid EmpresaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}

public record Departamento : DepartamentoCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }
}
