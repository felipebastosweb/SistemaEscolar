namespace SistemaEscolar.Site.Client.Models;

public record AlunoCadastrar
{
    public string Nome { get; set; } = string.Empty;
    public string NomeSocial { get; set; } = string.Empty;
    public DateOnly DataDeNascimento { get; set; }
    public string Rg { get; set; } = string.Empty;
    public string? RgUf { get; set; }
    public string? RgDataEmissao { get; set; }
    public string Naturalidade { get; set; } = string.Empty;
    public string Nacionalidade { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Nis { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    
    public string CodigoInep { get; set; } = string.Empty;
    public string CodigoDeSeguranca { get; set; } = string.Empty;
    
    public Guid EnderecoId { get; set; }
}

public record Aluno : AlunoCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }

    public ICollection<AlunoTurma> AlunosTurmas { get; set; } = [];
    public ICollection<Filiacao> Filiacoes { get; set; } = [];
    
    public Endereco? Endereco { get; set; }
}
