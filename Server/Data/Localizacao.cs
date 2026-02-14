namespace Server.Data;

using Microsoft.EntityFrameworkCore;
//using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public partial class Linguagem
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
}


public enum TipoRegiao { Pais = 1, Estado = 2, Cidade = 3, Bairro = 4 }

public class Regiao : BaseModel
{
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public TipoRegiao Tipo { get; set; } // Identifica o nível atual
    // O ID do pai (nulo se for uma região raiz)
    public int? RegiaoPaiId { get; set; }
    public virtual Regiao? RegiaoPai { get; set; }
    // As filhas
    public virtual ICollection<Regiao> SubRegioes { get; set; } = [];
    public virtual ICollection<Endereco> Enderecos { get; set; } = [];
}

[Index("Cep", Name = "Cep_Index")]
public partial class Endereco : AuditedModel
{
    public int RegiaoId { get; set; }
    [ForeignKey("RegiaoId")]
    public Regiao Regiao { get; set; } = null!;
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Complemento { get; set; } = string.Empty;
    public string Observacao { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    //[Column(TypeName = "geography")]
    //public Point Coordenadas { get; set; } = Point.Empty;
}


/*
var paises = context.Regioes
    .Include(r => r.SubRegioes)          // Traz Estados (ou Cidades se for direto)
        .ThenInclude(sr => sr.SubRegioes)   // Traz Cidades (se houver o nível intermediário)
            .ThenInclude(sr => sr.SubRegioes)   // Traz Bairros (se houver o nível intermediário)
    .Where(r => r.Tipo == TipoRegiao.Pais)
    .ToList();

foreach (var pais in paises)
{
    Console.WriteLine($"País: {pais.Nome}");

    foreach (var sub in pais.SubRegioes)
    {
        if (sub.Tipo == TipoRegiao.Cidade)
        {
            // O código sabe que este país tem cidades diretas
            Console.WriteLine($"  Cidade Direta: {sub.Nome}");
        }
        else if (sub.Tipo == TipoRegiao.Estado)
        {
            Console.WriteLine($"  Estado: {sub.Nome}");
            foreach (var cidade in sub.SubRegioes)
            {
                Console.WriteLine($"    Cidade do Estado: {cidade.Nome}");
            }
        }
    }
}
*/