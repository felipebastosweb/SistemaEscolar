namespace Server.Data;

public class Cliente : AuditedModel
{
    public ICollection<Venda> Vendas { get; set; } = [];
}
