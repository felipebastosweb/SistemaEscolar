namespace SistemaEscolar.Site.Data;

using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Site.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// Departamento 1xM Funcionários
public partial class Departamento
{
    public virtual ICollection<Funcionario> Funcionarios { get; set; } = [];
}

// Cargo 1xM Funcionários
public partial class Cargo
{
    public virtual ICollection<Funcionario> Funcionarios { get; set; } = [];
}

// O funcionário só pode acumular funções se tiver cadastros diferentes (diferentes matrrículas)
// Funcionario herda PessoaFisica
// Funcionário 1x1 CarteiraDeTrabalho
[Index("Matricula", Name = "Index_Matricula", IsUnique = true)]
public class Funcionario : AuditedModel
{
    /**
     * Vínvulos Empregatícios do Trabalhador com a Empresa
     */
    public string Matricula { get; set; } = string.Empty;
    public int CargaHorariaSemanal { get; set; }
    public int DepartamentoId { get; set; }
    [ForeignKey("DepartamentoId")]
    public Departamento Departamento { get; set; } = null!;
    public int CargoId { get; set; }
    [ForeignKey("CargoId")]
    public Cargo Cargo { get; set; } = null!;
    public CarteiraDeTrabalho CarteiraDeTrabalho { get; set; } = null!;
    // O número do PIS é único
    public string NumeroDoSeguroSocial { get; set; } = string.Empty;
    // O funcionário pode ter mais de uma carteira de trabalho
    public string NumeroCarteiraDeTrabalho { get; set; } = string.Empty;
    public DateTime DataDeAdmissao { get; set; } = DateTime.Now;
    public DateTime? DataDeDemissao { get; set; }
    [Precision(10,2)]
    public decimal SalarioBase { get; set; }
    public bool Ativo { get; set; }
    public ICollection<Salario> HistoricoSalarial { get; set; } = [];
    public ICollection<FuncionarioDependente> Dependentes { get; set; } = [];
}


public class CarteiraDeTrabalho : AuditedModel
{
    public int FuncionarioId { get; set; }
    [ForeignKey(nameof(FuncionarioId))]
    public virtual Funcionario? Funcionario { get; set; } = null!;
    public string Numero { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public DateTime? DataDeEmissao { get; set; }
    public string Uf { get; set; } = string.Empty;
}

public enum GrauDeParentesco
{
    Filho,
    Filha,
    Conjuge,
    Pai,
    Mae,
    Irmao,
    Irma,
    Outro
}

public class FuncionarioDependente : AuditedModel
{
    public int FuncionarioId { get; set; }
    [ForeignKey(nameof(FuncionarioId))]
    public Funcionario? Funcionario { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataDeNascimento { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public GrauDeParentesco GrauDeParentesco { get; set; }
}

public class Salario : AuditedModel
{
    public int FuncionarioId { get; set; }
    [ForeignKey(nameof(FuncionarioId))]
    public virtual Funcionario Funcionario { get; set; } = null!;
    public Money? ValorBruto { get; set; }
    public Money? ValorLiquido { get; set; }
    public ICollection<SalarioDesconto> Descontos { get; set; } = [];
}

public class SalarioDesconto : AuditedModel
{
    public int SalarioId { get; set; }
    [ForeignKey(nameof(SalarioId))]
    public virtual Salario? Salario { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public Money? Valor { get; set; }
}