using System.Linq;
using System.Net;
using System.Net.Http.Json;
using BetaDotnetApi;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BetaDotnetApi.Tests;

public class DespedidaWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ClientesDb>));
            if (descriptor is not null) services.Remove(descriptor);
            services.AddDbContext<ClientesDb>(o => o.UseInMemoryDatabase("DespedidaEndpointTests"));
        });
    }
}

public class DespedidaEndpointTests : IClassFixture<DespedidaWebApplicationFactory>
{
    private readonly HttpClient _client;

    public DespedidaEndpointTests(DespedidaWebApplicationFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Nombre_presente_devuelve_200_con_la_despedida()
    {
        var respuesta = await _client.GetAsync("/despedida?nombre=Ana");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("Hasta pronto, Ana", await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Nombre_ausente_devuelve_400_con_codigo_nombre_requerido()
    {
        var respuesta = await _client.GetAsync("/despedida");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var error = await respuesta.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Equal("NOMBRE_REQUERIDO", error?.Codigo);
    }

    [Fact]
    public async Task Nombre_con_espacios_al_inicio_y_al_final_se_recorta()
    {
        var respuesta = await _client.GetAsync("/despedida?nombre=%20%20Ana%20%20");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("Hasta pronto, Ana", await respuesta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Nombre_compuesto_solo_por_espacios_devuelve_400_con_codigo_nombre_requerido()
    {
        var respuesta = await _client.GetAsync("/despedida?nombre=%20%20%20");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var error = await respuesta.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Equal("NOMBRE_REQUERIDO", error?.Codigo);
    }
}
