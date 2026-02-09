namespace SistemaEscolar.Site.Services;

using SistemaEscolar.Site.Data;

public interface IReceitaService
{
    ICollection<ReceitaMostrar> GetReceitas();
    bool Salvar();
}

public class ReceitaService
{
    public ICollection<ReceitaMostrar> GetReceitas()
    {
        return new List<ReceitaMostrar>();
    }

    public bool Salvar()
    {
        return true;
    }
}
