namespace RentaVehiculos.Negocio.Utilidades;

public static class Filtros
{
    public static List<T> Filtrar<T>(IEnumerable<T> origen, Func<T, bool> condicion)
    {
        var resultado = new List<T>();

        foreach (var elemento in origen)
        {
            if (condicion(elemento))
                resultado.Add(elemento);
        }

        return resultado;
    }
}
