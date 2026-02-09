using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class EnderecoService(HttpClient http)
{
    private const string Endpoint = "api/Enderecos";

    public async Task<List<Endereco>> GetAllAsync() => 
        await http.GetFromJsonAsync<List<Endereco>>(Endpoint) ?? [];

    public async Task<Endereco?> GetByIdAsync(Guid id) => 
        await http.GetFromJsonAsync<Endereco>($"{Endpoint}/{id}");

    public async Task CreateAsync(EnderecoCadastrar model) => 
        await http.PostAsJsonAsync(Endpoint, model);

    public async Task UpdateAsync(Guid id, EnderecoCadastrar model) => 
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);

    public async Task DeleteAsync(Guid id) => 
        await http.DeleteAsync($"{Endpoint}/{id}");
}
