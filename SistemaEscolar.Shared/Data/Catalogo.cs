namespace SistemaEscolar.Shared.Data;

using System.ComponentModel.DataAnnotations.Schema;


// Departamento
public class CategoriaCadastrar
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? Imagem { get; set; }
    public ICollection<ProdutoMostrar> Produtos { get; set; } = [];
    // TODO: incluid atributos de SEO
    // (1) Definir as categorias dos produtos
}

public class CategoriaMostrar
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? Imagem { get; set; }
    public ICollection<ProdutoMostrar> Produtos { get; set; } = [];
    // TODO: incluid atributos de SEO
    // (1) Definir as categorias dos produtos
}


public partial class ProdutoCadastrar
{
    public string Nome { get; set; } = string.Empty;
    public string Imagem { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty; // códido para controle interno
    public decimal EstoqueAtual { get; set; } = 0;
    public int CategoriaId { get; set; }
    public int FabricanteId { get; set; }
    public bool Ativo { get; set; }

    // (2) Definir os dados iniciais do Produto
    // (2) Registrar o Produto: Incluir nome, descrição, imagens
    // () 
}

public partial class ProdutoMostrar
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Imagem { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty; // códido para controle interno
    public decimal EstoqueAtual { get; set; } = 0;
    public int CategoriaId { get; set; }
    public CategoriaMostrar Categoria { get; set; } = null!;
    public int FabricanteId { get; set; }
    public FabricanteMostrar Fabricante { get; set; } = null!;
    public ICollection<CompraItemMostrar> CompraItems { get; set; } = [];
    public bool Ativo { get; set; }

    // (2) Definir os dados iniciais do Produto
    // (2) Registrar o Produto: Incluir nome, descrição, imagens
    // () 
}
