using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class CargoService(HttpClient http)
{
    private const string Endpoint = "api/Cargos";

    public async Task<List<Cargo>> GetAllAsync() => 
        await http.GetFromJsonAsync<List<Cargo>>(Endpoint) ?? [];

    public async Task<Cargo?> GetByIdAsync(Guid id) => 
        await http.GetFromJsonAsync<Cargo>($"{Endpoint}/{id}");

    public async Task CreateAsync(CargoCadastrar model) => 
        await http.PostAsJsonAsync(Endpoint, model);

    public async Task UpdateAsync(Guid id, CargoCadastrar model) => 
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);

    public async Task DeleteAsync(Guid id) => 
        await http.DeleteAsync($"{Endpoint}/{id}");
}
