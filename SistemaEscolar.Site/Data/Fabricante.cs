using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEscolar.Site.Data;


public class Fabricante : BaseModel
{
    public string Nome { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Imagem { get; set; } = null!;
    // opencart - SEO (meta title, description e keywords)
    public ICollection<Produto> Produtos { get; set; } = [];
}
