namespace SistemaEscolar.Site.Data;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

public partial class Empresa
{
    public ICollection<Venda> Vendas { get; set; } = [];
}


public class Venda : AuditedModel
{
    public int EmpresaId { get; set; }
    [ForeignKey("EmpresaId")]
    public Empresa Empresa { get; set; } = null!;
    public int ClienteId { get; set; }
    [ForeignKey("ClienteId")]
    public Cliente Cliente { get; set; } = null!;
    public ICollection<VendaItem> VendaItems { get; set; } = [];
}

public class VendaItem : AuditedModel
{
    public int Quantidade { get; set; }
    public int VendaId { get; set; }
    [ForeignKey("VendaId")]
    public Venda Venda { get; set; } = null!;
    public int CompraItemId { get; set; }
    [ForeignKey("CompraItemId")]
    public virtual CompraItem CompraItem { get; set; } = null!;
}

