namespace SistemaEscolar.Shared.Data;

using System.ComponentModel.DataAnnotations.Schema;


public class FabricanteCadastrar
{
    public string Nome { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Imagem { get; set; } = null!;
    // opencart - SEO (meta title, description e keywords)
    public ICollection<ProdutoMostrar> Produtos { get; set; } = [];
}

public class FabricanteMostrar
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Imagem { get; set; } = null!;
    // opencart - SEO (meta title, description e keywords)
    public ICollection<ProdutoMostrar> Produtos { get; set; } = [];
}
