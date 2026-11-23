using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Server.Data;

// AtividadeDoNegocio MxN Empresa
public class AtividadeDoNegocio : AuditedModel
{
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Descricao {  get; set; } = string.Empty;
    public ICollection<EmpresaAtividade> EmpresaAtividades { get; set; } = [];
}

// Empresa MxN Departamento
// Empresa MxN Cargo
// Empresa MxN AtividadeDoNegocio
// Empresa herda PessoaJuridica
public partial class Empresa : BaseModel
{
    public string RazaoSocial { get; set; } = string.Empty;
    public string NomeFantasia { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public DateTime? DataDeAbertura { get; set; }
    public DateTime? DataDeEncerramento { get; set; }
    public Guid EnderecoId { get; set; }
    [ForeignKey("EnderecoId")]
    public Endereco Endereco { get; set; } = null!;
}

public partial class Endereco
{
    public Guid? EmpresaId { get; set; }
    [ForeignKey("EmpresaId")]
    public Empresa? Empresa { get; set; }
}

// Atividades do Negócio (CNAES)
// Associação MxN Empresa
public class EmpresaAtividade
{
    public Guid Id { get; set; }
    public Guid EmpresaId { get; set; }
    [ForeignKey(nameof(EmpresaId))]
    public virtual Empresa Empresa { get; set; } = null!;
    public int AtividadeDoNegocioId { get; set; }
    [ForeignKey(nameof(AtividadeDoNegocioId))]
    public AtividadeDoNegocio AtividadeDoNegocio { get; set; } = null!;
    public bool Principal { get; set; }
}

// Departamento MxN Empresa
public partial class Departamento : AuditedModel
{
    public int EmpresaId { get; set; }
    [ForeignKey("EmpresaId")]
    public Empresa Empresa { get; set; } = null!;
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}

// Cargo MxN Empresa
public partial class Cargo : AuditedModel
{
    public int EmpresaId { get; set; }
    [ForeignKey("EmpresaId")]
    public Empresa Empresa { get; set; } = null!;
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}


