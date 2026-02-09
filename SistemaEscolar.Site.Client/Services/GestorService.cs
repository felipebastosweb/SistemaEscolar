using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class GestorService(HttpClient http)
{
    private const string Endpoint = "api/Gestores";
    public async Task<List<Gestor>> GetAllAsync() => await http.GetFromJsonAsync<List<Gestor>>(Endpoint) ?? [];
    public async Task<Gestor?> GetByIdAsync(Guid id) => await http.GetFromJsonAsync<Gestor>($"{Endpoint}/{id}");
    public async Task CreateAsync(GestorCadastrar model) => await http.PostAsJsonAsync(Endpoint, model);
    public async Task UpdateAsync(Guid id, GestorCadastrar model) => await http.PutAsJsonAsync($"{Endpoint}/{id}", model);
    public async Task DeleteAsync(Guid id) => await http.DeleteAsync($"{Endpoint}/{id}");
}
