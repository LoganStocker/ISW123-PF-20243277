using System.Globalization;

namespace RentaVehiculos.Negocio.Utilidades;

public static class Extensiones
{
    public static string AFormatoMoneda(this decimal monto)
    {
        return monto.ToString("C2", new CultureInfo("es-DO"));
    }

    public static bool ContieneSinMayusculas(this string texto, string buscado)
    {
        return texto.Contains(buscado, StringComparison.OrdinalIgnoreCase);
    }
}
