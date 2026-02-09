namespace SistemaEscolar.Shared.Data;

using System.ComponentModel.DataAnnotations.Schema;


public enum UnidadeInsumo
{
    Kg,
    Litros,
    Unidade,
    Pacote,
}


public class InsumoCadastar
{
    public string Nome { get; set; } = string.Empty;
    public double QuantidadeEmEstoque { get; set; }
    public UnidadeInsumo Unidade { get; set; } // kg, litros, un
    public DateOnly DataDeValidade { get; set; }
    public double AlertaMinimo { get; set; } // Para avisar quando estiver acabando
    public ICollection<ItemReceitaMostrar> ItensReceita { get; set; } = [];
}


public class InsumoMostrar
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public double QuantidadeEmEstoque { get; set; }
    public UnidadeInsumo Unidade { get; set; } // kg, litros, un
    public DateOnly DataDeValidade { get; set; }
    public double AlertaMinimo { get; set; } // Para avisar quando estiver acabando

    public ICollection<ItemReceitaMostrar> ItensReceita { get; set; } = [];
}

public class ItemReceitaMostrar
{
    public Guid Id { get; set; }
    public int InsumoId { get; set; }
    [ForeignKey(nameof(InsumoId))]
    public virtual InsumoMostrar Insumo { get; set; } = null!;
    public decimal QuantidadeNecessaria { get; set; } // Por porção
}


public class ReceitaCadastrar
{
    public string Nome { get; set; } = string.Empty;
    public ICollection<ItemReceitaMostrar> Ingredientes { get; set; } = [];
}

public class ReceitaMostrar
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public ICollection<ItemReceitaMostrar> Ingredientes { get; set; } = [];
}

public class ProducaoMerenda
{
}