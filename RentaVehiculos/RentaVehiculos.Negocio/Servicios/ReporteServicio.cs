using System.Globalization;
using System.Reflection;
using System.Text;
using RentaVehiculos.Datos.ConexionesCambiosDB;
using RentaVehiculos.Datos.Modelos;
using RentaVehiculos.Negocio.Utilidades;

namespace RentaVehiculos.Negocio.Servicios;

public class ReporteServicio
{
    private static readonly CultureInfo Cultura = new("es-DO");
    private readonly VehiculoDatos _vehiculoDatos = new();
    private readonly ReservaDatos _reservaDatos = new();

    public string GenerarReporteFlota(string? busqueda)
    {
        var vehiculos = _vehiculoDatos.ObtenerVehiculos();

        if (!string.IsNullOrWhiteSpace(busqueda))
            vehiculos = Filtros.Filtrar(vehiculos, v =>
                v.Placa.ContieneSinMayusculas(busqueda) ||
                v.Marca.ContieneSinMayusculas(busqueda) ||
                v.Modelo.ContieneSinMayusculas(busqueda));

        var columnas = ObtenerColumnas();
        var sb = new StringBuilder();

        sb.AppendLine("REPORTE DE FLOTA");
        sb.AppendLine(string.Join(" | ", columnas.Select(c => c.Atributo.Titulo)));

        foreach (var vehiculo in vehiculos)
        {
            var valores = new List<string>();

            foreach (var columna in columnas)
            {
                object? valor = columna.Propiedad.GetValue(vehiculo);
                valores.Add(valor is decimal monto ? monto.AFormatoMoneda() : valor?.ToString() ?? "");
            }

            sb.AppendLine(string.Join(" | ", valores));
        }

        sb.AppendLine($"Total de vehiculos: {vehiculos.Count}");
        return sb.ToString();
    }

    public string GenerarReporteReservas(EstadoReserva? estado)
    {
        var reservas = _reservaDatos.ObtenerReservas();

        if (estado != null)
            reservas = Filtros.Filtrar(reservas, r => r.Estado == estado);

        var sb = new StringBuilder();
        decimal suma = 0;

        sb.AppendLine("REPORTE DE RESERVAS");

        foreach (var reserva in reservas)
        {
            sb.AppendLine(LineaReserva(reserva));
            suma += reserva.Total;
        }

        sb.AppendLine($"Total de reservas: {reservas.Count}");
        sb.AppendLine($"Suma de totales: {suma.AFormatoMoneda()}");
        return sb.ToString();
    }

    public async Task<string> GenerarReporteReservasAsync(EstadoReserva? estado, CancellationToken cancelacion)
    {
        var reservas = await Task.Run(() => _reservaDatos.ObtenerReservas(), cancelacion);

        if (estado != null)
            reservas = Filtros.Filtrar(reservas, r => r.Estado == estado);

        var sb = new StringBuilder();
        decimal suma = 0;

        sb.AppendLine("REPORTE DE RESERVAS");

        foreach (var reserva in reservas)
        {
            cancelacion.ThrowIfCancellationRequested();
            sb.AppendLine(LineaReserva(reserva));
            suma += reserva.Total;
            await Task.Delay(200, cancelacion);
        }

        sb.AppendLine($"Total de reservas: {reservas.Count}");
        sb.AppendLine($"Suma de totales: {suma.AFormatoMoneda()}");
        return sb.ToString();
    }

    private static List<(PropertyInfo Propiedad, ColumnaAtributo Atributo)> ObtenerColumnas()
    {
        var columnas = new List<(PropertyInfo Propiedad, ColumnaAtributo Atributo)>();

        foreach (var propiedad in typeof(Vehiculo).GetProperties())
        {
            var atributo = propiedad.GetCustomAttribute<ColumnaAtributo>();

            if (atributo != null)
                columnas.Add((propiedad, atributo));
        }

        return columnas.OrderBy(c => c.Atributo.Orden).ToList();
    }

    private static string LineaReserva(Reserva reserva)
    {
        return $"{reserva.IdReserva} | Vehiculo {reserva.IdVehiculo} | Cliente {reserva.IdCliente} | " +
               $"{reserva.FechaInicio.ToString("dd/MM/yyyy", Cultura)} | {reserva.Dias} dias | " +
               $"{reserva.Estado} | {reserva.Total.AFormatoMoneda()}";
    }
}
