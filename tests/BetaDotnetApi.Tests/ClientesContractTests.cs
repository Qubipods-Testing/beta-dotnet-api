using System.Linq;
using System.Text.Json;
using BetaDotnetApi;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BetaDotnetApi.Tests;

public class ClientesContractWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ClientesDb>));
            if (descriptor is not null) services.Remove(descriptor);
            services.AddDbContext<ClientesDb>(o => o.UseInMemoryDatabase("ClientesContractTests"));
        });
    }
}

/// <summary>
/// Observa la respuesta real de GET /api/clientes/{id} para cada ejemplo del contrato
/// publicado clientes-api (.ai-stack/contracts/clientes-api/contract.json) y la deja en
/// .agentos/contracts/observed/clientes-api/&lt;ejemplo&gt;.json para check.mjs --role provider.
/// Los clientes 101 y 102 se siembran aquí con los mismos id, nombreCompleto y fechaAlta que
/// los ejemplos del contrato, sin tocar Semilla.Cargar ni el ClienteDto de producción.
/// </summary>
public class ClientesContractTests : IClassFixture<ClientesContractWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ClientesContractTests(ClientesContractWebApplicationFactory factory)
    {
        _client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ClientesDb>();
        if (!db.Clientes.Any(c => c.Id == 101))
            db.Clientes.Add(new Cliente { Id = 101, NombreCompleto = "Ana Pérez", FechaAlta = new DateTime(2025, 10, 1) });
        if (!db.Clientes.Any(c => c.Id == 102))
            db.Clientes.Add(new Cliente { Id = 102, NombreCompleto = "Luis Gómez", FechaAlta = new DateTime(2026, 10, 20) });
        db.SaveChanges();
    }

    [Theory]
    [InlineData("cliente-nuevo", 102)]
    [InlineData("cliente-frecuente", 101)]
    [InlineData("cliente-inexistente", 999)]
    public async Task Ejemplo_del_contrato_clientes_api_observa_la_respuesta_real(string ejemplo, int id)
    {
        var respuesta = await _client.GetAsync($"/api/clientes/{id}");
        var cuerpoTexto = await respuesta.Content.ReadAsStringAsync();
        using var cuerpo = JsonDocument.Parse(cuerpoTexto);

        var dir = Path.Combine(RepoRoot.Encontrar(), ".agentos", "contracts", "observed", "clientes-api");
        Directory.CreateDirectory(dir);
        await File.WriteAllTextAsync(
            Path.Combine(dir, $"{ejemplo}.json"),
            JsonSerializer.Serialize(new { status = (int)respuesta.StatusCode, body = cuerpo.RootElement }));
    }
}

internal static class RepoRoot
{
    public static string Encontrar()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null && !File.Exists(Path.Combine(dir, "BetaDotnetApi.sln")))
            dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
        return dir ?? throw new InvalidOperationException("No se encontró BetaDotnetApi.sln desde " + AppContext.BaseDirectory);
    }
}
