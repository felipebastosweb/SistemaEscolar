namespace SistemaEscolar.Site.Data;

using System.ComponentModel.DataAnnotations.Schema;

public enum UnidadeInsumo
{
    Kg,
    Litros,
    Unidade,
    Pacote,
}

public class Insumo : AuditedModel
{
    public string Nome { get; set; } = string.Empty;
    public double QuantidadeEmEstoque { get; set; }
    public UnidadeInsumo Unidade { get; set; } // kg, litros, un
    public DateOnly DataDeValidade { get; set; }
    public double AlertaMinimo { get; set; } // Para avisar quando estiver acabando
    public int CompraItemId { get; set; }
    [ForeignKey("CompraItemId")]
    public virtual CompraItem CompraItem { get; set; } = null!;
    public ICollection<ItemReceita> ItensReceita { get; set; } = [];
}

public class ItemReceita : AuditedModel
{
    public int InsumoId { get; set; }
    [ForeignKey("InsumoId")]
    public virtual Insumo Insumo { get; set; } = null!;
    public double QuantidadeNecessaria { get; set; } // Por porção
}

public class Receita : AuditedModel
{
    public string Nome { get; set; } = string.Empty;
    public List<ItemReceita> Ingredientes { get; set; } = new();
}

public class ProducaoMerenda : AuditedModel
{
    public Guid ReceitaId { get; set; }
    [ForeignKey("ReceitaId")]
    public virtual Receita Receita { get; set; } = null!;
    public int NumeroDePorcoes { get; set; }
    public DateOnly DataDeProducao { get; set; }
}