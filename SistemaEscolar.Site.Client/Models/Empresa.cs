namespace SistemaEscolar.Site.Client.Models;

public record EmpresaAtividadeCadastrar
{
    public Guid EmpresaId { get; set; }
    public Guid AtividadeDoNegocioId { get; set; }
    public bool Principal { get; set; }
}

public record EmpresaAtividade : EmpresaAtividadeCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public record EmpresaCadastrar
{
    // PessoaJuridica fields
    public string RazaoSocial { get; set; } = string.Empty;
    public string NomeFantasia { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public DateTime? DataDeAbertura { get; set; }
    public DateTime? DataDeEncerramento { get; set; }
    
    public Guid? EnderecoId { get; set; }
}

public record Empresa : EmpresaCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }

    public ICollection<Departamento> Departamentos { get; set; } = [];
    public ICollection<Cargo> Cargos { get; set; } = [];
    public ICollection<EmpresaAtividade> EmpresaAtividades { get; set; } = [];
    public Gestor? Gestor { get; set; }
}
