namespace SistemaEscolar.Site.Data;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

public partial class Empresa
{
    public ICollection<Compra> Compras { get; set; } = [];
}

public class Fornecedor : AuditedModel
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Site { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public virtual ICollection<Compra> Compras { get; set; } = [];
}


public class Compra : AuditedModel
{
    [Precision(10, 2)]
    public decimal CustoTotal { get; set; }
    public int EmpresaId { get; set; }
    [ForeignKey("EmpresaId")]
    public virtual Empresa Empresa { get; set; } = null!;
    public int FornecedorId { get; set; }
    [ForeignKey("FornecedorId")]
    public virtual Fornecedor Fornecedor { get; set; } = null!;
    public ICollection<CompraItem> CompraItems { get; set; } = [];
    public string NumeroDaNotaFiscal { get; set; } = string.Empty;
    public DateTime DataDaCompra { get; set; } = DateTime.Now;

    // (2) Pedido de Compra: Planejar uma compra
    // (3) Atualizar a compra depois de efetivada
}

public class CompraItem : AuditedModel
{
    public int CompraId { get; set; }
    [ForeignKey("CompraId")]
    public virtual Compra Compra { get; set; } = null!;
    public int ProdutoId { get; set; }
    [ForeignKey("ProdutoId")]
    public virtual Produto Produto { get; set; } = null!;
    public string CodigoDeBarras { get; set; } = string.Empty;
    [Precision(7, 2)]
    public decimal PrecoDeCompra { get; set; }
    [Precision(8, 2)]
    public decimal PrecoDeVenda { get; set; }
    public int Quantidade { get; set; }
    public DateOnly? DataDeValidade { get; set; } // Aplicável apenas a produtos perecíveis

    // (3) Registrar os itens recebidos
    // Conferência Física: Verificar quantidade e qualidade
    // Recebimento Fiscal: Conferir pedido de compra e Nota Fiscal Eletrônica, garantindo que os impostos estejam corretos
    // Registrar a Entrada da mercadoria no sistema de gestão de estoque
    // 
}


