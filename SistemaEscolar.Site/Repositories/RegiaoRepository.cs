using SistemaEscolar.Site.Data;

namespace SistemaEscolar.Site.Repositories;

public class RegiaoRepository
{
    private ApplicationDbContext? context { get; set; }
    public RegiaoRepository(ApplicationDbContext _context)
    {
        context = _context;
    }

    public int RegiaoCadastrar(Regiao regiao)
    {
        context!.Add(regiao);
        return context!.SaveChanges();
    }

    public ICollection<Regiao> RegiaoListar()
    {
        return context!.Regiao.ToList();
    }

    public Regiao? Regiao(int Id)
    {
        return context!.Regiao.SingleOrDefault(r => r.Id == Id);
    }

    public bool RegiaoAlterar(Regiao regiao)
    {
        var mudancas = context!.Update(regiao);
        //mudancas.
        //context!.
        return true;
    }

}
