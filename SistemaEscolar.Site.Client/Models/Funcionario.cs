namespace SistemaEscolar.Site.Client.Models;

public record FuncionarioCadastrar
{
    public string Matricula { get; set; } = string.Empty;
    public int CargaHorariaSemanal { get; set; }
    public Guid DepartamentoId { get; set; }
    public Guid CargoId { get; set; }
    
    public string NumeroDoSeguroSocial { get; set; } = string.Empty;
    public string NumeroCarteiraDeTrabalho { get; set; } = string.Empty;
    public DateTime DataDeAdmissao { get; set; }
    public DateTime? DataDeDemissao { get; set; }
    public decimal SalarioBase { get; set; }
    public bool Ativo { get; set; }
}

public record Funcionario : FuncionarioCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }

    public Departamento? Departamento { get; set; }
    public Cargo? Cargo { get; set; }
    public CarteiraDeTrabalho? CarteiraDeTrabalho { get; set; }
    public ICollection<Salario> HistoricoSalarial { get; set; } = [];
    public ICollection<FuncionarioDependente> Dependentes { get; set; } = [];
}

public record CarteiraDeTrabalhoCadastrar
{
    public Guid FuncionarioId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public DateTime? DataDeEmissao { get; set; }
    public string Uf { get; set; } = string.Empty;
}

public record CarteiraDeTrabalho : CarteiraDeTrabalhoCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public enum GrauDeParentesco
{
    Filho, Filha, Conjuge, Pai, Mae, Irmao, Irma, Outro
}

public record FuncionarioDependenteCadastrar
{
    public Guid FuncionarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataDeNascimento { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public GrauDeParentesco GrauDeParentesco { get; set; }
}

public record FuncionarioDependente : FuncionarioDependenteCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public record SalarioCadastrar
{
    public Guid FuncionarioId { get; set; }
    public Money? ValorBruto { get; set; }
    public Money? ValorLiquido { get; set; }
}

public record Salario : SalarioCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public ICollection<SalarioDesconto> Descontos { get; set; } = [];
}

public record SalarioDescontoCadastrar
{
    public Guid SalarioId { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public Money? Valor { get; set; }
}

public record SalarioDesconto : SalarioDescontoCadastrar
{
    public Guid Id { get; set; }
}
