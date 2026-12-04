namespace BetaDotnetApi;

public static class Despedidas
{
    public const string PrefijoDespedida = "Hasta pronto, ";

    public static string Formatear(string nombre) => $"{PrefijoDespedida}{nombre}";
}
