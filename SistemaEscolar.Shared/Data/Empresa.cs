namespace SistemaEscolar.Shared.Data;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


public class EmpresaCadastrar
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
}

public class EmpresaMostrar
{
    public Guid Id { get; set; }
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
}