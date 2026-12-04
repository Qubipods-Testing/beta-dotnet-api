using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using BetaDotnetApi;
using Xunit;

namespace BetaDotnetApi.Tests;

public class DespedidaEndpointTests
{
    private static readonly JsonSerializerOptions JsonOpciones = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public async Task AC_01_01_1_nombre_presente_devuelve_200_con_la_despedida()
    {
        using var factory = new ClientesApiFactory();
        var client = factory.CreateClient();

        var respuesta = await client.GetAsync("/despedida?nombre=Ana");
        var cuerpo = await respuesta.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("Hasta pronto, Ana", cuerpo);
    }

    [Fact]
    public async Task AC_01_01_2_nombre_ausente_devuelve_400_con_codigo_nombre_requerido()
    {
        using var factory = new ClientesApiFactory();
        var client = factory.CreateClient();

        var respuesta = await client.GetAsync("/despedida");
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<ErrorDto>(JsonOpciones);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("NOMBRE_REQUERIDO", cuerpo!.Codigo);
    }

    [Fact]
    public async Task AC_01_01_3_nombre_con_espacios_al_inicio_y_al_final_se_recorta()
    {
        using var factory = new ClientesApiFactory();
        var client = factory.CreateClient();

        var respuesta = await client.GetAsync("/despedida?nombre=  Ana  ");
        var cuerpo = await respuesta.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("Hasta pronto, Ana", cuerpo);
    }

    [Fact]
    public async Task AC_01_01_4_nombre_compuesto_solo_por_espacios_devuelve_400_con_codigo_nombre_requerido()
    {
        using var factory = new ClientesApiFactory();
        var client = factory.CreateClient();

        var respuesta = await client.GetAsync("/despedida?nombre=   ");
        var cuerpo = await respuesta.Content.ReadFromJsonAsync<ErrorDto>(JsonOpciones);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("NOMBRE_REQUERIDO", cuerpo!.Codigo);
    }
}
