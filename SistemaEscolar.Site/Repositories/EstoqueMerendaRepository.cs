namespace SistemaEscolar.Shared.Repositories;

using SistemaEscolar.Site.Data;


// Services/EstoqueService.cs
public interface IEstoqueRepository
{
    List<Insumo> GetInsumos();
    void AdicionarInsumo(Insumo insumo);
    bool ValidarEBaixarEstoque(int receitaId, int numAlunos);
    void ReporEstoque(int insumoId, double quantidade);
}



public class EstoqueMerendaRepository : IEstoqueRepository
{
    private List<Insumo> _insumos = new();
    private readonly IReceitaRepository _receitaService;

    public EstoqueMerendaRepository(IReceitaRepository receitaService)
    {
        _receitaService = receitaService;
    }

    public List<Insumo> GetInsumos() => _insumos;

    public void AdicionarInsumo(Insumo insumo) => _insumos.Add(insumo);

    public bool ValidarEBaixarEstoque(int receitaId, int numAlunos)
    {
        var receita = _receitaService.GetReceitas().FirstOrDefault(r => r.Id == receitaId);
        if (receita == null) return false;

        // 1. Validar se TODOS os itens têm estoque suficiente
        foreach (var item in receita.Ingredientes)
        {
            var insumo = _insumos.FirstOrDefault(i => i.Id == item.InsumoId);
            if (insumo == null || insumo.QuantidadeEmEstoque < (item.QuantidadeNecessaria * numAlunos))
            {
                return false; // Estoque insuficiente
            }
        }

        // 2. Se chegou aqui, há estoque. Vamos baixar.
        foreach (var item in receita.Ingredientes)
        {
            var insumo = _insumos.First(i => i.Id == item.InsumoId);
            insumo.QuantidadeEmEstoque -= (item.QuantidadeNecessaria * numAlunos);
        }

        return true;
    }

    public void ReporEstoque(int insumoId, double quantidade)
    {
        var insumo = _insumos.FirstOrDefault(i => i.Id == insumoId);
        if (insumo != null) insumo.QuantidadeEmEstoque += quantidade;
    }
}