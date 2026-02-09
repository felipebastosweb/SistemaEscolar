using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class RegiaoService(HttpClient http)
{
    private const string Endpoint = "api/Regioes";

    public async Task<List<Regiao>> GetAllAsync() => 
        await http.GetFromJsonAsync<List<Regiao>>(Endpoint) ?? [];

    public async Task<Regiao?> GetByIdAsync(Guid id) => 
        await http.GetFromJsonAsync<Regiao>($"{Endpoint}/{id}");

    public async Task CreateAsync(RegiaoCadastrar model) => 
        await http.PostAsJsonAsync(Endpoint, model);

    public async Task UpdateAsync(Guid id, RegiaoCadastrar model) => 
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);

    public async Task DeleteAsync(Guid id) => 
        await http.DeleteAsync($"{Endpoint}/{id}");
}
