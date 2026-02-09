using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class AlunoService(HttpClient http)
{
    private const string Endpoint = "api/Alunos";

    public async Task<List<Aluno>> GetAllAsync() => 
        await http.GetFromJsonAsync<List<Aluno>>(Endpoint) ?? [];

    public async Task<Aluno?> GetByIdAsync(Guid id) => 
        await http.GetFromJsonAsync<Aluno>($"{Endpoint}/{id}");

    public async Task CreateAsync(AlunoCadastrar model) => 
        await http.PostAsJsonAsync(Endpoint, model);

    public async Task UpdateAsync(Guid id, AlunoCadastrar model) => 
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);

    public async Task DeleteAsync(Guid id) => 
        await http.DeleteAsync($"{Endpoint}/{id}");
}
