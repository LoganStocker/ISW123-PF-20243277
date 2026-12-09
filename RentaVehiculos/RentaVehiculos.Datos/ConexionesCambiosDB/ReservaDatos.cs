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

    public Deposito AgregarReserva(Reserva reserva, decimal montoDeposito)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();

        try
        {
            string sqlReserva = @"INSERT INTO Reservas
                                      (IdVehiculo, IdCliente, FechaInicio, FechaFinPactada,
                                       Dias, Total, Recargo, Estado, DiasRetraso)
                                  OUTPUT INSERTED.IdReserva
                                  VALUES
                                      (@IdVehiculo, @IdCliente, @FechaInicio, @FechaFinPactada,
                                       @Dias, @Total, @Recargo, @Estado, @DiasRetraso)";

            using var comandoReserva = new SqlCommand(sqlReserva, conexion, transaccion);
            comandoReserva.Parameters.AddWithValue("@IdVehiculo", reserva.IdVehiculo);
            comandoReserva.Parameters.AddWithValue("@IdCliente", reserva.IdCliente);
            comandoReserva.Parameters.AddWithValue("@FechaInicio", reserva.FechaInicio);
            comandoReserva.Parameters.AddWithValue("@FechaFinPactada", reserva.FechaFinPactada);
            comandoReserva.Parameters.AddWithValue("@Dias", reserva.Dias);
            comandoReserva.Parameters.AddWithValue("@Total", reserva.Total);
            comandoReserva.Parameters.AddWithValue("@Recargo", reserva.Recargo);
            comandoReserva.Parameters.AddWithValue("@Estado", reserva.Estado.ToString());
            comandoReserva.Parameters.AddWithValue("@DiasRetraso", reserva.DiasRetraso);
            reserva.IdReserva = (int)comandoReserva.ExecuteScalar();

            string sqlDeposito = @"INSERT INTO Depositos (IdReserva, Monto, FechaDeposito)
                                   OUTPUT INSERTED.IdDeposito
                                   VALUES (@IdReserva, @Monto, @FechaDeposito)";

            using var comandoDeposito = new SqlCommand(sqlDeposito, conexion, transaccion);
            comandoDeposito.Parameters.AddWithValue("@IdReserva", reserva.IdReserva);
            comandoDeposito.Parameters.AddWithValue("@Monto", montoDeposito);
            comandoDeposito.Parameters.AddWithValue("@FechaDeposito", reserva.FechaInicio);
            int idDeposito = (int)comandoDeposito.ExecuteScalar();

            string sqlVehiculo = @"UPDATE Vehiculos SET Estado = @Estado
                                   WHERE IdVehiculo = @IdVehiculo";

            using var comandoVehiculo = new SqlCommand(sqlVehiculo, conexion, transaccion);
            comandoVehiculo.Parameters.AddWithValue("@Estado", EstadoVehiculo.Rentado.ToString());
            comandoVehiculo.Parameters.AddWithValue("@IdVehiculo", reserva.IdVehiculo);
            comandoVehiculo.ExecuteNonQuery();

            transaccion.Commit();
            return new Deposito(idDeposito, reserva.IdReserva, montoDeposito, reserva.FechaInicio);
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    public void EditarReserva(Reserva reserva, decimal nuevoMontoDeposito)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();

        try
        {
            string sqlReserva = @"UPDATE Reservas
                                  SET FechaFinPactada = @FechaFinPactada,
                                      Dias = @Dias,
                                      Total = @Total
                                  WHERE IdReserva = @IdReserva";

            using var comandoReserva = new SqlCommand(sqlReserva, conexion, transaccion);
            comandoReserva.Parameters.AddWithValue("@FechaFinPactada", reserva.FechaFinPactada);
            comandoReserva.Parameters.AddWithValue("@Dias", reserva.Dias);
            comandoReserva.Parameters.AddWithValue("@Total", reserva.Total);
            comandoReserva.Parameters.AddWithValue("@IdReserva", reserva.IdReserva);
            comandoReserva.ExecuteNonQuery();

            string sqlDeposito = @"UPDATE Depositos SET Monto = @Monto
                                   WHERE IdReserva = @IdReserva";

            using var comandoDeposito = new SqlCommand(sqlDeposito, conexion, transaccion);
            comandoDeposito.Parameters.AddWithValue("@Monto", nuevoMontoDeposito);
            comandoDeposito.Parameters.AddWithValue("@IdReserva", reserva.IdReserva);
            comandoDeposito.ExecuteNonQuery();

            transaccion.Commit();
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    public void CancelarReserva(int idReserva)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();

        try
        {
            string sqlReserva = @"UPDATE Reservas SET Estado = @Estado
                                  WHERE IdReserva = @IdReserva";

            using var comandoReserva = new SqlCommand(sqlReserva, conexion, transaccion);
            comandoReserva.Parameters.AddWithValue("@Estado", EstadoReserva.Cancelada.ToString());
            comandoReserva.Parameters.AddWithValue("@IdReserva", idReserva);
            comandoReserva.ExecuteNonQuery();

            string sqlDeposito = @"UPDATE Depositos SET MontoDevuelto = Monto
                                   WHERE IdReserva = @IdReserva";

            using var comandoDeposito = new SqlCommand(sqlDeposito, conexion, transaccion);
            comandoDeposito.Parameters.AddWithValue("@IdReserva", idReserva);
            comandoDeposito.ExecuteNonQuery();

            string sqlVehiculo = @"UPDATE Vehiculos SET Estado = @Estado
                                   WHERE IdVehiculo = (SELECT IdVehiculo FROM Reservas
                                                       WHERE IdReserva = @IdReserva)";

            using var comandoVehiculo = new SqlCommand(sqlVehiculo, conexion, transaccion);
            comandoVehiculo.Parameters.AddWithValue("@Estado", EstadoVehiculo.Disponible.ToString());
            comandoVehiculo.Parameters.AddWithValue("@IdReserva", idReserva);
            comandoVehiculo.ExecuteNonQuery();

            transaccion.Commit();
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    public void RegistrarDevolucion(int idReserva, DateTime fechaDevolucion, int diasRetraso,
                                    decimal recargo, decimal montoDevuelto, List<Pago> pagos)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();

        try
        {
            string sqlReserva = @"UPDATE Reservas
                                  SET FechaDevolucion = @FechaDevolucion,
                                      DiasRetraso = @DiasRetraso,
                                      Recargo = @Recargo,
                                      Estado = @Estado
                                  WHERE IdReserva = @IdReserva";

            using var comandoReserva = new SqlCommand(sqlReserva, conexion, transaccion);
            comandoReserva.Parameters.AddWithValue("@FechaDevolucion", fechaDevolucion);
            comandoReserva.Parameters.AddWithValue("@DiasRetraso", diasRetraso);
            comandoReserva.Parameters.AddWithValue("@Recargo", recargo);
            comandoReserva.Parameters.AddWithValue("@Estado", EstadoReserva.Devuelta.ToString());
            comandoReserva.Parameters.AddWithValue("@IdReserva", idReserva);
            comandoReserva.ExecuteNonQuery();

            string sqlDeposito = @"UPDATE Depositos SET MontoDevuelto = @MontoDevuelto
                                   WHERE IdReserva = @IdReserva";

            using var comandoDeposito = new SqlCommand(sqlDeposito, conexion, transaccion);
            comandoDeposito.Parameters.AddWithValue("@MontoDevuelto", montoDevuelto);
            comandoDeposito.Parameters.AddWithValue("@IdReserva", idReserva);
            comandoDeposito.ExecuteNonQuery();

            string sqlVehiculo = @"UPDATE Vehiculos SET Estado = @Estado
                                   WHERE IdVehiculo = (SELECT IdVehiculo FROM Reservas
                                                       WHERE IdReserva = @IdReserva)";

            using var comandoVehiculo = new SqlCommand(sqlVehiculo, conexion, transaccion);
            comandoVehiculo.Parameters.AddWithValue("@Estado", EstadoVehiculo.Disponible.ToString());
            comandoVehiculo.Parameters.AddWithValue("@IdReserva", idReserva);
            comandoVehiculo.ExecuteNonQuery();

            foreach (var pago in pagos)
            {
                string sqlPago = @"INSERT INTO Pagos (IdReserva, Concepto, Monto, FechaPago)
                                   VALUES (@IdReserva, @Concepto, @Monto, @FechaPago)";

                using var comandoPago = new SqlCommand(sqlPago, conexion, transaccion);
                comandoPago.Parameters.AddWithValue("@IdReserva", idReserva);
                comandoPago.Parameters.AddWithValue("@Concepto", pago.Concepto.ToString());
                comandoPago.Parameters.AddWithValue("@Monto", pago.Monto);
                comandoPago.Parameters.AddWithValue("@FechaPago", pago.FechaPago);
                comandoPago.ExecuteNonQuery();
            }

            transaccion.Commit();
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    public void CambiarPrecioVehiculo(int idVehiculo, decimal nuevoPrecio, decimal porcentajeDeposito)
    {
        using var conexion = ConexionBD.CrearConexion();
        conexion.Open();
        using var transaccion = conexion.BeginTransaction();

        try
        {
            string sqlVehiculo = @"UPDATE Vehiculos SET PrecioPorDia = @Precio
                                   WHERE IdVehiculo = @IdVehiculo";

            using var comandoVehiculo = new SqlCommand(sqlVehiculo, conexion, transaccion);
            comandoVehiculo.Parameters.AddWithValue("@Precio", nuevoPrecio);
            comandoVehiculo.Parameters.AddWithValue("@IdVehiculo", idVehiculo);
            comandoVehiculo.ExecuteNonQuery();

            string sqlReservas = @"UPDATE Reservas SET Total = Dias * @Precio
                                   WHERE IdVehiculo = @IdVehiculo AND Estado = @Estado";

            using var comandoReservas = new SqlCommand(sqlReservas, conexion, transaccion);
            comandoReservas.Parameters.AddWithValue("@Precio", nuevoPrecio);
            comandoReservas.Parameters.AddWithValue("@IdVehiculo", idVehiculo);
            comandoReservas.Parameters.AddWithValue("@Estado", EstadoReserva.Activa.ToString());
            comandoReservas.ExecuteNonQuery();

            string sqlDepositos = @"UPDATE d SET d.Monto = ROUND(r.Total * @Porcentaje, 2)
                                    FROM Depositos d
                                    INNER JOIN Reservas r ON r.IdReserva = d.IdReserva
                                    WHERE r.IdVehiculo = @IdVehiculo AND r.Estado = @Estado";

            using var comandoDepositos = new SqlCommand(sqlDepositos, conexion, transaccion);
            comandoDepositos.Parameters.AddWithValue("@Porcentaje", porcentajeDeposito);
            comandoDepositos.Parameters.AddWithValue("@IdVehiculo", idVehiculo);
            comandoDepositos.Parameters.AddWithValue("@Estado", EstadoReserva.Activa.ToString());
            comandoDepositos.ExecuteNonQuery();

            transaccion.Commit();
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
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
