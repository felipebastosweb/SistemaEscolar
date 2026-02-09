using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SistemaEscolar.Site.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();

builder.Services.AddScoped<AnoLetivoService>();
builder.Services.AddScoped<SegmentoService>();
builder.Services.AddScoped<SerieService>();
builder.Services.AddScoped<TurmaService>();
builder.Services.AddScoped<AlunoService>();
builder.Services.AddScoped<EmpresaService>();
builder.Services.AddScoped<GestorService>();
builder.Services.AddScoped<FuncionarioService>();
builder.Services.AddScoped<DepartamentoService>();
builder.Services.AddScoped<CargoService>();
builder.Services.AddScoped<AtividadeDoNegocioService>();
builder.Services.AddScoped<EnderecoService>();
builder.Services.AddScoped<RegiaoService>();

await builder.Build().RunAsync();
