namespace SistemaEscolar.Site.Data;

public partial class Aluno
{
    public int Id { get; set; } // ID no SQLite
    public Guid RemoteId { get; set; } // ID no Servidor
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
    // Censo Escolar
    public string CodigoInep { get; set; } = string.Empty; // EducaCenso - Governo Federal
    // Código de Segurança do Aluno
    public string CodigoDeSeguranca { get; set; } = string.Empty; // Governo Estadual
    public int EnderecoId { get; set; }
    public virtual Endereco Endereco { get; set; } = null!;
    public ICollection<AlunoTurma> AlunosTurmas { get; set; } = [];
    public ICollection<Filiacao> Filiacoes { get; set; } = [];
}

