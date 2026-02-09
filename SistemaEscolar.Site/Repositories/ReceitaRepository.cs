namespace SistemaEscolar.Shared.Repositories;

using SistemaEscolar.Site.Data;

public interface IReceitaRepository
{
    ICollection<Receita> GetReceitas();
}


public class ReceitaRepository
{
    public ICollection<Receita> GetReceitas()
    {
        return new List<Receita>();
    }
}
