namespace SistemaEscolar.Site.Data;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

public abstract class BaseModel
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
}


public abstract class AuditedModel : BaseModel
{
    public string AutorId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ArquivedAt { get; set; }
}


[Owned]
public class Money
{
    public string Currency { get; set; } = "BRL";
    public decimal Value { get; set; }

    public Money() { }

    // Construtor opcional para fácil inicialização
    public Money(decimal value, string currency = "BRL")
    {
        Value = value;
        Currency = currency;
    }
    // Métodos de ajuda para operações (opcional, mas útil)
    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
        {
            throw new InvalidOperationException("Cannot add money of different currencies.");
        }
        return new Money(a.Value + b.Value, a.Currency);
    }

    public static Money operator -(Money a, Money b)
    {
        if (a.Currency != b.Currency)
        {
            throw new InvalidOperationException("Cannot subtract money of different currencies.");
        }
        return new Money(a.Value - b.Value, a.Currency);
    }

    public static Money operator *(Money a, int fator)
    {
        return new Money(a.Value * fator, a.Currency);
    }

    public static Money operator /(Money a, int fator)
    {
        return new Money(a.Value / fator, a.Currency);
    }

    public override string ToString() => $"{Value:C} {Currency}";
}


