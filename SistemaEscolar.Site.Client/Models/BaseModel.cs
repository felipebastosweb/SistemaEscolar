namespace SistemaEscolar.Site.Client.Models;

public abstract record BaseModel
{
    public Guid Id { get; set; }
}

public abstract record AuditedModel : BaseModel
{
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }
}

public record Money
{
    public decimal Value { get; set; }
    public string Currency { get; set; } = "BRL";
}
