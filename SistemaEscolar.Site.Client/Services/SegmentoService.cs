using System.Net.Http.Json;
using SistemaEscolar.Site.Client.Models;

namespace SistemaEscolar.Site.Client.Services;

public class SegmentoService(HttpClient http)
{
    private const string Endpoint = "api/Segmentos";

    public async Task<List<Segmento>> GetAllAsync() => 
        await http.GetFromJsonAsync<List<Segmento>>(Endpoint) ?? [];

    public async Task<Segmento?> GetByIdAsync(Guid id) => 
        await http.GetFromJsonAsync<Segmento>($"{Endpoint}/{id}");

    public async Task CreateAsync(SegmentoCadastrar model) => 
        await http.PostAsJsonAsync(Endpoint, model);

    public async Task UpdateAsync(Guid id, SegmentoCadastrar model) => 
        await http.PutAsJsonAsync($"{Endpoint}/{id}", model);

    public async Task DeleteAsync(Guid id) => 
        await http.DeleteAsync($"{Endpoint}/{id}");
}
