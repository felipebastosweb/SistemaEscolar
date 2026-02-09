namespace SistemaEscolar.Site.Client.Models;

public record RegiaoCadastrar
{
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public int Tipo { get; set; } // Enum?
    public Guid? RegiaoPaiId { get; set; }
}

public record Regiao : RegiaoCadastrar
{
    public Guid Id { get; set; }
    public ICollection<Regiao> SubRegioes { get; set; } = [];
}

public record EnderecoCadastrar
{
    public Guid RegiaoId { get; set; }
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Complemento { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    // Coordenadas might be complex for Client, skipping or string representation?
    // public Point Coordenadas? 
    // Blazor typically doesn't use NTS types directly unless referencing library.
}

public record Endereco : EnderecoCadastrar
{
    public Guid Id { get; set; }
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }

    public Regiao? Regiao { get; set; }
}
