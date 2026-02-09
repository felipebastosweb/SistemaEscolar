using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class SerieService(HttpClient http)
{
    private const string Endpoint = "api/Series";

    public async Task<List<Serie>> GetAllAsync() => 
        await http.GetFromJsonAsync<List<Serie>>(Endpoint) ?? [];

    public async Task<Serie?> GetByIdAsync(Guid id) => 
        await http.GetFromJsonAsync<Serie>($"{Endpoint}/{id}");

    public async Task CreateAsync(SerieCadastrar model) => 
        await http.PostAsJsonAsync(Endpoint, model);

    public async Task UpdateAsync(Guid id, SerieCadastrar model) => 
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);

    public async Task DeleteAsync(Guid id) => 
        await http.DeleteAsync($"{Endpoint}/{id}");
}
