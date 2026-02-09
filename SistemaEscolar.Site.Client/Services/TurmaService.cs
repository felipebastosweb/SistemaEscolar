using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class TurmaService(HttpClient http)
{
    private const string Endpoint = "api/Turmas";

    public async Task<List<Turma>> GetAllAsync() => 
        await http.GetFromJsonAsync<List<Turma>>(Endpoint) ?? [];

    public async Task<Turma?> GetByIdAsync(Guid id) => 
        await http.GetFromJsonAsync<Turma>($"{Endpoint}/{id}");

    public async Task CreateAsync(TurmaCadastrar model) => 
        await http.PostAsJsonAsync(Endpoint, model);

    public async Task UpdateAsync(Guid id, TurmaCadastrar model) => 
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);

    public async Task DeleteAsync(Guid id) => 
        await http.DeleteAsync($"{Endpoint}/{id}");
}
