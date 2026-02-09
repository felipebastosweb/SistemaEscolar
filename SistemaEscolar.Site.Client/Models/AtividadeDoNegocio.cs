namespace SistemaEscolar.Site.Client.Models;

public record AtividadeDoNegocioCadastrar
{
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}

public record AtividadeDoNegocio : AtividadeDoNegocioCadastrar
{
    public Guid Id { get; set; }
    // Not including collections here to avoid circular depth, unless needed.
    // public ICollection<EmpresaAtividade> EmpresaAtividades { get; set; } = [];
}
