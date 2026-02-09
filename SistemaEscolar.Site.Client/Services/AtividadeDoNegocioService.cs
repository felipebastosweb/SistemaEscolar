using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class AtividadeDoNegocioService(HttpClient http)
{
    private const string Endpoint = "api/AtividadesDoNegocio";

    public async Task<List<AtividadeDoNegocio>> GetAllAsync() => 
        await http.GetFromJsonAsync<List<AtividadeDoNegocio>>(Endpoint) ?? [];

    public async Task<AtividadeDoNegocio?> GetByIdAsync(Guid id) => 
        await http.GetFromJsonAsync<AtividadeDoNegocio>($"{Endpoint}/{id}");

    public async Task CreateAsync(AtividadeDoNegocioCadastrar model) => 
        await http.PostAsJsonAsync(Endpoint, model);

    public async Task UpdateAsync(Guid id, AtividadeDoNegocioCadastrar model) => 
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);

    public async Task DeleteAsync(Guid id) => 
        await http.DeleteAsync($"{Endpoint}/{id}");
}
