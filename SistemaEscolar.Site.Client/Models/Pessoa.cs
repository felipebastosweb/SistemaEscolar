namespace SistemaEscolar.Site.Client.Models;

public record LinguagemCadastrar
{
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
}

public record Linguagem : LinguagemCadastrar
{
    public Guid Id { get; set; }
}

public record GeneroCadastrar
{
    public string Nome { get; set; } = string.Empty;
    public Guid LinguagemId { get; set; }
}

public record Genero : GeneroCadastrar
{
    public Guid Id { get; set; }
    public Linguagem? Linguagem { get; set; }
}

public record TipoFiliacaoCadastrar
{
    public string Nome { get; set; } = string.Empty;
}

public record TipoFiliacao : TipoFiliacaoCadastrar
{
    public Guid Id { get; set; }
}

public record FiliacaoCadastrar
{
    public Guid PessoaFisicaId { get; set; }
    public Guid TipoFiliacaoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
}

public record Filiacao : FiliacaoCadastrar
{
    public Guid Id { get; set; }
    public TipoFiliacao? TipoFiliacao { get; set; }
}
