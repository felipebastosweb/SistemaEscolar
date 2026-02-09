namespace SistemaEscolar.Shared.Data;


public partial class Empresa
{
    public ICollection<CompraMostrar> Compras { get; set; } = [];
}


public class CompraCadastrar
{
    public decimal CustoTotal { get; set; }
    public int EmpresaId { get; set; }
    public int FornecedorId { get; set; }
    public ICollection<CompraItemMostrar> CompraItems { get; set; } = [];
    public string NumeroDaNotaFiscal { get; set; } = string.Empty;
    public DateTime DataDaCompra { get; set; } = DateTime.Now;

    // (2) Pedido de Compra: Planejar uma compra
    // (3) Atualizar a compra depois de efetivada
}

public class CompraMostrar
{
    public Guid Id { get; set; }
    public decimal CustoTotal { get; set; }
    public int EmpresaId { get; set; }
    public int FornecedorId { get; set; }
    public string NumeroDaNotaFiscal { get; set; } = string.Empty;
    public DateTime DataDaCompra { get; set; } = DateTime.Now;
    public ICollection<CompraItemMostrar> CompraItems { get; set; } = [];
}

public class CompraItemCadastrar
{
    public int CompraId { get; set; }
    public int ProdutoId { get; set; }
    public string CodigoDeBarras { get; set; } = string.Empty;
    public decimal PrecoDeCompra { get; set; }
    public decimal PrecoDeVenda { get; set; }
    public int Quantidade { get; set; }
    public DateOnly? DataDeValidade { get; set; } // Aplicável apenas a produtos perecíveis

    // (3) Registrar os itens recebidos
    // Conferência Física: Verificar quantidade e qualidade
    // Recebimento Fiscal: Conferir pedido de compra e Nota Fiscal Eletrônica, garantindo que os impostos estejam corretos
    // Registrar a Entrada da mercadoria no sistema de gestão de estoque
    // 
}



public class CompraItemMostrar
{
    public Guid Id { get; set; }
    public Guid CompraId { get; set; }
    public int ProdutoId { get; set; }
    public string CodigoDeBarras { get; set; } = string.Empty;
    public decimal PrecoDeCompra { get; set; }
    public decimal PrecoDeVenda { get; set; }
    public int Quantidade { get; set; }
    public DateOnly? DataDeValidade { get; set; } // Aplicável apenas a produtos perecíveis

    // (3) Registrar os itens recebidos
    // Conferência Física: Verificar quantidade e qualidade
    // Recebimento Fiscal: Conferir pedido de compra e Nota Fiscal Eletrônica, garantindo que os impostos estejam corretos
    // Registrar a Entrada da mercadoria no sistema de gestão de estoque
    // 
}