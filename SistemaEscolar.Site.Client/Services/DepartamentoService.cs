using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class DepartamentoService(HttpClient http)
{
    private const string Endpoint = "api/Departamentos";

    public async Task<List<Departamento>> GetAllAsync() => 
        await http.GetFromJsonAsync<List<Departamento>>(Endpoint) ?? [];

    public async Task<Departamento?> GetByIdAsync(Guid id) => 
        await http.GetFromJsonAsync<Departamento>($"{Endpoint}/{id}");

    public async Task CreateAsync(DepartamentoCadastrar model) => 
        await http.PostAsJsonAsync(Endpoint, model);

    public async Task UpdateAsync(Guid id, DepartamentoCadastrar model) => 
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);

    public async Task DeleteAsync(Guid id) => 
        await http.DeleteAsync($"{Endpoint}/{id}");
}
