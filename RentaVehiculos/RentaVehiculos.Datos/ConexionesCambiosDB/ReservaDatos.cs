using Microsoft.Data.SqlClient;
using RentaVehiculos.Datos.Modelos;

namespace RentaVehiculos.Datos.ConexionesCambiosDB;

public class ReservaDatos
{
    public List<Reserva> ObtenerReservas()
    {
        var lista = new List<Reserva>();

        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT IdReserva, IdVehiculo, IdCliente, FechaInicio,
                              FechaFinPactada, FechaDevolucion, Dias, Total,
                              Recargo, Estado, DiasRetraso
                       FROM Reservas";

        using var comando = new SqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        while (lector.Read())
            lista.Add(ConvertirAReserva(lector));

        return lista;
    }

    public Reserva? ObtenerReservaPorId(int idReserva)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();

        string sql = @"SELECT IdReserva, IdVehiculo, IdCliente, FechaInicio,
                              FechaFinPactada, FechaDevolucion, Dias, Total,
                              Recargo, Estado, DiasRetraso
                       FROM Reservas
                       WHERE IdReserva = @IdReserva";

        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@IdReserva", idReserva);

        using var lector = comando.ExecuteReader();

        if (lector.Read())
            return ConvertirAReserva(lector);

        return null;
    }

    private Reserva ConvertirAReserva(SqlDataReader lector)
    {
        DateTime? fechaDevolucion =
            lector["FechaDevolucion"] is DateTime fecha ? fecha : null;

        return new Reserva
        {
            IdReserva = (int)lector["IdReserva"],
            IdVehiculo = (int)lector["IdVehiculo"],
            IdCliente = (int)lector["IdCliente"],
            FechaInicio = (DateTime)lector["FechaInicio"],
            FechaFinPactada = (DateTime)lector["FechaFinPactada"],
            FechaDevolucion = fechaDevolucion,
            Dias = (int)lector["Dias"],
            Total = (decimal)lector["Total"],
            Recargo = (decimal)lector["Recargo"],
            Estado = Enum.Parse<EstadoReserva>((string)lector["Estado"]),
            DiasRetraso = (int)lector["DiasRetraso"]
        };
    }
}
