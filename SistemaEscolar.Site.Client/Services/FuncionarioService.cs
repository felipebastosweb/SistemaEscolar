using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class FuncionarioService(HttpClient http)
{
    private const string Endpoint = "api/Funcionarios";
    public async Task<List<Funcionario>> GetAllAsync() => await http.GetFromJsonAsync<List<Funcionario>>(Endpoint) ?? [];
    public async Task<Funcionario?> GetByIdAsync(Guid id) => await http.GetFromJsonAsync<Funcionario>($"{Endpoint}/{id}");
    public async Task CreateAsync(FuncionarioCadastrar model) => await http.PostAsJsonAsync(Endpoint, model);
    public async Task UpdateAsync(Guid id, FuncionarioCadastrar model) => await http.PutAsJsonAsync($"{Endpoint}/{id}", model);
    public async Task DeleteAsync(Guid id) => await http.DeleteAsync($"{Endpoint}/{id}");
}
