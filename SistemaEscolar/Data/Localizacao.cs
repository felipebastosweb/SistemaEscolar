namespace SistemaEscolar.Data;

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
    public DateTime CriadoEm { get; set; }
}

public partial class Endereco
{
    public int RegiaoId { get; set; }
    public Regiao Regiao { get; set; } = null!;
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Complemento { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public Point Coordenadas { get; set; } = Point.Empty;
    public DateTime CriadoEm { get; set; }
}
