namespace SistemaEscolar.Site.Client.Models;

public record TurmaCadastrar
{
    public Guid SerieId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int QuantidadeDeAlunos { get; set; } = 0;
    public int QuantidadeMinimaDeAlunos { get; set; } = 0;
    public int QuantidadeMaximaDeAlunos { get; set; } = 0;
    public int QuantidadeDeVagas { get; set; } = 0;
}

public record Turma : TurmaCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }

    public ICollection<AlunoTurma> AlunosTurmas { get; set; } = [];
}

public record AlunoTurmaCadastrar
{
    public Guid AlunoId { get; set; }
    public Guid TurmaId { get; set; }
    public DateTime DataDeMatricula { get; set; }
    public DateTime? DataDeDesligamento { get; set; }
}

public record AlunoTurma : AlunoTurmaCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }
}
