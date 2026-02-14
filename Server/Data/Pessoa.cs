namespace Server.Data;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Genero : AuditedModel
{
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;
    public int LinguagemId { get; set; }
    [ForeignKey("LinguagemId")]
    public virtual Linguagem Linguagem { get; set; } = null!;
    public virtual ICollection<PessoaFisica> PessoasFisicas { get; set; } = [ ];
}


[Index("Cpf", Name ="Index_Cpf", IsUnique = false)]
public abstract class PessoaFisica : AuditedModel
{
    [StringLength(250)]
    public string Nome { get; set; } = string.Empty;
    [StringLength(250)]
    public string NomeSocial { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public int GeneroId { get; set; }
    public virtual Genero Genero { get; set; } = null!;
    public int? EnderecoId { get; set; }
    [ForeignKey("EnderecoId")]
    public virtual Endereco? Endereco { get; set; }
    public ICollection<Filiacao> Filiacoes { get; set; } = [];
}


public class TipoFiliacao : BaseModel
{
    public string Nome { get; set; } = string.Empty;
    public ICollection<Filiacao> Filiacoes { get; set; } = [];
}

public class Filiacao : AuditedModel
{
    public int PessoaFisicaId { get; set; }
    [ForeignKey("PessoaFisicaId")]
    public virtual PessoaFisica PessoaFisica { get; set; } = null!;
    public int TipoFiliacaoId { get; set; }
    [ForeignKey("TipoFiliacaoId")]
    public TipoFiliacao TipoFiliacao { get; set; } = null!;
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
}


[Owned]
public class DocIdentidade
{
    public string Cpf { get; set; } = string.Empty;
    public string? Rg { get; set; }
    public string? RgUf { get; set; }
    public string? RgDataEmissao { get; set; }
    public string Naturalidade { get; set; } = string.Empty;
    public string Nacionalidade { get; set; } = string.Empty;
}

[Owned]
public class DocTituloDeEleitor : AuditedModel
{
    public string? TituloDeEleitor { get; set; }
    public string? Zona { get; set; }
    public string? Secao { get; set; }
}

[Index("Cnpj", Name = "Index_Cnpj", IsUnique = true)]
public abstract class PessoaJuridica : AuditedModel
{
    [StringLength(250)]
    public string RazaoSocial { get; set; } = string.Empty;
    [StringLength(250)]
    public string NomeFantasia { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public DateTime? DataDeAbertura { get; set; }
    public DateTime? DataDeEncerramento { get; set; }
    public int? EnderecoId { get; set; }
    [ForeignKey("EnderecoId")]
    public virtual Endereco? Endereco { get; set; }
    public virtual ICollection<EmpresaAtividade> EmpresaAtividades { get; set; } = [];
    public virtual ICollection<Departamento> Departamentos { get; set; } = [];
    public virtual ICollection<Cargo> Cargos { get; set; } = [];
}

