namespace SistemaEscolar.Site.Data;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;


// Departamento
public class Categoria : AuditedModel
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? Imagem { get; set; }
    public ICollection<Produto> Produtos { get; set; } = [];
    // TODO: incluid atributos de SEO
    // (1) Definir as categorias dos produtos
}


public partial class Produto : AuditedModel
{
    public string Nome { get; set; } = string.Empty;
    public string Imagem { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty; // códido para controle interno
    [Precision(10,3)]
    public decimal EstoqueAtual { get; set; } = 0;
    public int CategoriaId { get; set; }
    [ForeignKey("CategoriaId")]
    public Categoria Categoria { get; set; } = null!;
    public int FabricanteId { get; set; }
    [ForeignKey("FabricanteId")]
    public virtual Fabricante Fabricante { get; set; } = null!;
    public ICollection<CompraItem> CompraItems { get; set; } = [];
    public bool Ativo { get; set; }

    // (2) Definir os dados iniciais do Produto
    // (2) Registrar o Produto: Incluir nome, descrição, imagens
    // () 
}
