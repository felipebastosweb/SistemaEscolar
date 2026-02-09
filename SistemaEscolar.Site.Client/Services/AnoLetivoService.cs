using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class AnoLetivoService(HttpClient http)
{
    private const string Endpoint = "api/AnosLetivos";

    public async Task<List<AnoLetivo>> GetAllAsync()
    {
        return await http.GetFromJsonAsync<List<AnoLetivo>>(Endpoint) ?? [];
    }

    public async Task<AnoLetivo?> GetByIdAsync(Guid id)
    {
        // Note: The backend controller might expect int, but we send Guid. 
        // If backend is strictly int, this will fail. We assume backend will be updated to Guid.
        return await http.GetFromJsonAsync<AnoLetivo>($"{Endpoint}/{id}");
    }

    public async Task CreateAsync(AnoLetivoCadastrar model)
    {
        await http.PostAsJsonAsync(Endpoint, model);
    }

    public async Task UpdateAsync(Guid id, AnoLetivoCadastrar model)
    {
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);
    }

    public async Task DeleteAsync(Guid id)
    {
        await http.DeleteAsync($"{Endpoint}/{id}");
    }
}
