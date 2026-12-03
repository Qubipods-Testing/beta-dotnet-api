using BetaDotnetApi;
using Xunit;

namespace BetaDotnetApi.Tests;

public class DespedidasTests
{
    [Fact]
    public void Formatear_antepone_el_prefijo_de_despedida_al_nombre() =>
        Assert.Equal("Hasta pronto, Ana", Despedidas.Formatear("Ana"));
}
