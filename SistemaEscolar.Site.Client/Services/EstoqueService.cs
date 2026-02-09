namespace SistemaEscolar.Site.Services;

using SistemaEscolar.Site.Data;

public interface IEstoqueService
{
    ICollection<InsumoMostrar> GetInsumos();

    bool BaixarEstoque(int receitaId, decimal numeroDePorcoes);
}


public class EstoqueService : IEstoqueService
{
    public ICollection<InsumoMostrar> GetInsumos()
    {
        return new List<InsumoMostrar>();
    }

    public bool BaixarEstoque(int receitaId, decimal numeroDePorcoes)
    {
        return true;
    }
}
