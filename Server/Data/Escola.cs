namespace Server.Data;

using System.ComponentModel.DataAnnotations.Schema;


public partial class Empresa
{
    public string CodigoInep { get; set; } = string.Empty; // Código do Censo Escolar - Governo Federal
    public Gestor Gestor { get; set; } = null!;
    public ICollection<AnoLetivo> AnosLetivos { get; set; } = [];
}



// Diretor Escolar
public class Gestor : AuditedModel
{
    public int EmpresaId { get; set; }
    [ForeignKey("EmpresaId")]
    public virtual Empresa Empresa { get; set; } = null!;
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

}

public class AnoLetivo : AuditedModel
{
    public int Ano { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataDeInicio { get; set; } = DateTime.Now;
    public DateTime? DataDeEncerramento { get; set; }
    public int EmpresaId { get; set; }
    [ForeignKey("EmpresaId")]
    public Empresa Empresa { get; set; } = null!;
    public ICollection<Segmento> Segmentos { get; set; } = [];
}

// Categoria do Curso
public class Segmento : AuditedModel
{
    public int AnoLetivoId { get; set; }
    [ForeignKey("AnoLetivoId")]
    public AnoLetivo AnoLetivo { get; set; } = null!;
    public string Nome { get; set; } = string.Empty;
    public ICollection<Serie> Series { get; set; } = [];
}

// Curso
public class Serie : AuditedModel
{
    public int SegmentoId { get; set; }
    [ForeignKey("SegmentoId")]
    public Segmento Segmento { get; set; } = null!;
    public string Nome { get; set; } = string.Empty;
    public int IdadeAdequada { get; set; }
    public DateOnly DataDeNascimentoMinima { get; set; }
    public ICollection<Turma> Turmas { get; set; } = [];
}


public class Turma : AuditedModel
{
    public int SerieId { get; set; }
    [ForeignKey("SerieId")]
    public Serie Serie { get; set; } = null!;
    public string Nome { get; set; } = string.Empty;
    public int QuantidadeDeAlunos { get; set; } = 0; // total de alunos matriculados
    public int QuantidadeMinimaDeAlunos { get; set; } = 0; // quantidade mínima para formar uma turma
    public int QuantidadeMaximaDeAlunos { get; set; } = 0; // capacidade total de alunos na sala
    public int QuantidadeDeVagas { get; set; } = 0; // capacidade total - total de alunos matriculados
    public ICollection<AlunoTurma> AlunosTurmas { get; set; } = [];
}

public class AlunoTurma : AuditedModel
{
    public int AlunoId { get; set; }
    [ForeignKey("AlunoId")]
    public Aluno Aluno { get; set; } = null!;
    public int TurmaId { get; set; }
    [ForeignKey("TurmaId")]
    public Turma Turma { get; set; } = null!;
    public DateTime DataDeMatricula { get; set; } = DateTime.Now;
    public DateTime? DataDeDesligamento { get; set; }
}

public class Aluno : AuditedModel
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
    // Censo Escolar
    public string CodigoInep { get; set; } = string.Empty; // EducaCenso - Governo Federal
    // Código de Segurança do Aluno
    public string CodigoDeSeguranca { get; set; } = string.Empty; // Governo Estadual
    public int EnderecoId { get; set; }
    [ForeignKey("EnderecoId")]
    public virtual Endereco Endereco { get; set; } = null!;
    public ICollection<AlunoTurma> AlunosTurmas { get; set; } = [];
    public ICollection<Filiacao> Filiacoes { get; set; } = [];
}


public class ResponsavelTipo : AuditedModel
{
    public string Nome { get; set; } = string.Empty;
}

public class Reponsavel : AuditedModel
{
    public int ResponsavelTipoId { get; set; }
    [ForeignKey("ResponsavelTipoId")]
    public virtual ResponsavelTipo ResponsavelTipo { get; set; } = null!;
    public string Nome { get; set; } = string.Empty;
}