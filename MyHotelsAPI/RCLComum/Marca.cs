using System.Globalization;

namespace RCLComum;

// Os textos fixos da marca e a maneira de mostrar valores e datas, num só sítio.
public static class Marca
{
    public const string Nome = "MyHotels";
    public const string Localizacao = "Hotéis em Portugal";
}

public static class Formatos
{
    private static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-PT");

    // 114 → "114,00 €" (vírgula, seja qual for a língua do computador ou do telemóvel)
    public static string Euros(decimal valor) => valor.ToString("N2", Portugues) + " €";

    public static string Dia(DateOnly data) => data.ToString("dd/MM/yyyy", Portugues);

    // A API guarda as datas com hora em UTC; aqui mostram-se na hora local.
    public static string Quando(DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm", Portugues);

    // 1 → "1 noite", 3 → "3 noites"
    public static string Conta(int numero, string singular, string plural) => $"{numero} {(numero == 1 ? singular : plural)}";
}
