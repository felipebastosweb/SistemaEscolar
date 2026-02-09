using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class EmpresaService(HttpClient http)
{
    private const string Endpoint = "api/Empresas";
    public async Task<List<Empresa>> GetAllAsync() => await http.GetFromJsonAsync<List<Empresa>>(Endpoint) ?? [];
    public async Task<Empresa?> GetByIdAsync(Guid id) => await http.GetFromJsonAsync<Empresa>($"{Endpoint}/{id}");
    public async Task CreateAsync(EmpresaCadastrar model) => await http.PostAsJsonAsync(Endpoint, model);
    public async Task UpdateAsync(Guid id, EmpresaCadastrar model) => await http.PutAsJsonAsync($"{Endpoint}/{id}", model);
    public async Task DeleteAsync(Guid id) => await http.DeleteAsync($"{Endpoint}/{id}");
}
